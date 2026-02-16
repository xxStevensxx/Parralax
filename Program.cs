using Raylib_cs;
using static Raylib_cs.Raylib;
using static Raylib_cs.ConfigFlags;
using System.Numerics;
using System.Runtime.ConstrainedExecution;

class Raylib
{

    public static void DrawImgCenter(Texture2D texture, Vector2 position, float angle)
    {

        DrawTexturePro(texture, new Rectangle(0, 0, texture.Width, texture.Height), new Rectangle(position.X, position.Y, texture.Width, texture.Height), new Vector2(texture.Width / 2, texture.Height / 2), angle, Color.White);

    }

    public static void Parallax(Texture2D parralax, Vector2 position)
    {

        DrawTexture(parralax, (int)position.X, (int)position.Y, Color.White);

    }

    public static int Main()
    {
         //const int screenWidth = 800;
        const int screenHeight = 600;

        int monitorSize = GetCurrentMonitor();
        int monitorWidth = GetMonitorWidth(monitorSize);
        int monitorHeight = GetMonitorHeight(monitorSize);


        InitWindow(1720, 1380, "Parallax");
        SetWindowState(ResizableWindow);
        SetTargetFPS(60);



        Texture2D texUFO = LoadTexture("assets/ufo.png");
        Texture2D texAnim = LoadTexture("assets/anim.png");
        int frameTimer = 0;
        float currentFrame = 0;
        int speedFrame = 0;
        float frameHeight = texAnim.Height / 3;
        Rectangle frameRec = new Rectangle(0, 0, texAnim.Width, texAnim.Height / 3);


        Texture2D TexBckgrnd = LoadTexture("assets/sun.png");
        Texture2D TexBckgrnd_middle = LoadTexture("assets/city_bckgrnd.png");
        Texture2D TexBckgrnd_front = LoadTexture("assets/city_bckgrnd_front.png");




        float angle = 0;

        float scrolling1 = 0f;
        float scrolling2 = 0f;
        float scrolling3 = 0f;



        while (!WindowShouldClose())
        {
            scrolling1 -= 0.2f;
            scrolling2 -= 0.2f;
            scrolling3 -= 0.6f;
            angle += 0.3f;

            if (scrolling2 < 0 - TexBckgrnd_middle.Width)
            {
                scrolling2 = scrolling2 + TexBckgrnd_middle.Width;
            }


            if (scrolling3 < 0 - TexBckgrnd_middle.Width)
            {
                scrolling3 = scrolling3 + TexBckgrnd_middle.Width;
            }


            // scroling
            frameTimer++;
            if (frameTimer >= speedFrame)
            {
                frameTimer = 0;
                currentFrame++;
                // eviter les sortie de sheet
                if (currentFrame > 4 - 1)
                {
                    currentFrame = 0;
                }
            }

            BeginDrawing();
            ClearBackground(Color.Black);

            DrawTextureV(TexBckgrnd, new Vector2(0, 0), Color.White);

            DrawTextureV(TexBckgrnd_middle, new Vector2(scrolling2, screenHeight - TexBckgrnd_middle.Height / 2), Color.White);
            DrawTextureV(TexBckgrnd_middle, new Vector2(scrolling2 + TexBckgrnd_middle.Width, screenHeight - TexBckgrnd_middle.Height / 2), Color.White);

            DrawTextureV(TexBckgrnd_front, new Vector2(scrolling3, screenHeight), Color.White);
            DrawTextureV(TexBckgrnd_front, new Vector2(scrolling3 + TexBckgrnd_front.Width - 150, screenHeight), Color.White);

            DrawImgCenter(texUFO, new Vector2(100, 100), angle);

            DrawText(currentFrame.ToString(), 10, 10, 55, Color.Purple);
            frameRec.Y = currentFrame * frameHeight;
            DrawTextureRec(texAnim, frameRec, new Vector2(100, 700), Color.White);

            EndDrawing();
        }

        UnloadTexture(texAnim);
        UnloadTexture(texUFO);
        UnloadTexture(TexBckgrnd);
        UnloadTexture(TexBckgrnd_front);
        UnloadTexture(TexBckgrnd_middle);

        CloseWindow();
        return 0;
    }
}