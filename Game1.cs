using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;

namespace monogame_01;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    List<Texture2D> personagem = new List<Texture2D>();
    Texture2D inimigo;

    List<Personagens> persons = new List<Personagens>();

    //controle de frames de animação
    int frameAtual = 0;
    float tempoAcumulado = 0f;
    float tempoPorFrame = 0.1f;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        inimigo = Content.Load<Texture2D>("duelist");
        for(int i = 0; i < 10; i++)
        {
            personagem.Add(Content.Load<Texture2D>($"frame_0{i}_delay-0.05s"));
            
        }
        persons.Add(new Personagens { Textura = personagem[0], X = 100, Y = 100, Largura = 125, Altura = 100 });
        persons.Add(new Personagens { Textura = inimigo, X = 600, Y = 100, Largura = 125, Altura = 100 });

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        tempoAcumulado += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (tempoAcumulado > tempoPorFrame)
        {
            frameAtual = (frameAtual + 1) % personagem.Count;
            tempoAcumulado -= tempoPorFrame;

            persons[0].Textura = personagem[frameAtual];
        }

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        if (Keyboard.GetState().IsKeyDown(Keys.A))
            persons[0].X -= 10;
        if (Keyboard.GetState().IsKeyDown(Keys.D))
            persons[0].X += 10;
        if (Keyboard.GetState().IsKeyDown(Keys.W))
            persons[0].Y -= 10; ; 
        if (Keyboard.GetState().IsKeyDown(Keys.S))
            persons[0].Y += 10;

        Rectangle personagemRect = new Rectangle(100, 100, 125, 100);

        if (persons[0].X >= persons[1].X - 100 && persons[0].X <= persons[1].X + 100 && persons[0].Y >= persons[1].Y - 100 && persons[0].Y <= persons[1].Y + 100)
        {
            Debug.WriteLine($"Colisão");
        }
        if (persons[0].Y >= persons[1].Y - 100 && persons[0].Y <= persons[1].Y + 100 && persons[0].X >= persons[1].X - 100 && persons[0].X <= persons[1].X + 100)
        {
            Debug.WriteLine($"Colisão");
        }
        else
        {
            Debug.WriteLine($"Sem Colisão");
        }

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        for(int i = 0; i < persons.Count; i++)
        {
            _spriteBatch.Draw(persons[i].Textura, new Rectangle(persons[i].X, persons[i].Y, persons[i].Largura, persons[i].Altura), Color.White);
        }
        _spriteBatch.End();

        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}
