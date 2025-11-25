using System;
using System.Drawing;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace OpenTK_winforms_z02
{

    public partial class Form1 : Form
    {
        private void UpdateCubeMode(string mode) { cubeRenderMode = mode; }

        private void btnCubeQ_Click(object sender, EventArgs e) { UpdateCubeMode("QUADS"); GlControl1.Invalidate(); }
        private void btnCubeT_Click(object sender, EventArgs e) { UpdateCubeMode("TRIANGLES"); GlControl1.Invalidate(); }

        private void numericXeye_ValueChanged(object sender, EventArgs e) { cameraPosX = (int)numericXeye.Value; GlControl1.Invalidate(); }
        private void numericYeye_ValueChanged(object sender, EventArgs e) { cameraPosY = (int)numericYeye.Value; GlControl1.Invalidate(); }
        private void numericZeye_ValueChanged(object sender, EventArgs e) { cameraPosZ = (int)numericZeye.Value; GlControl1.Invalidate(); }

        private void numericLight0Ambient_Red_ValueChanged(object sender, EventArgs e) { ambientLightColor[0] = (float)numericLight0Ambient_Red.Value / 100; GlControl1.Invalidate(); }
        private void numericLight0Ambient_Green_ValueChanged(object sender, EventArgs e) { ambientLightColor[1] = (float)numericLight0Ambient_Green.Value / 100; GlControl1.Invalidate(); }
        private void numericLight0Ambient_Blue_ValueChanged(object sender, EventArgs e) { ambientLightColor[2] = (float)numericLight0Ambient_Blue.Value / 100; GlControl1.Invalidate(); }

        private void numericLight0Difuse_Red_ValueChanged(object sender, EventArgs e) { diffuseLightColor[0] = (float)numericLight0Difuse_Red.Value / 100; GlControl1.Invalidate(); }
        private void numericLight0Difuse_Green_ValueChanged(object sender, EventArgs e) { diffuseLightColor[1] = (float)numericLight0Difuse_Green.Value / 100; GlControl1.Invalidate(); }
        private void numericLight0Difuse_Blue_ValueChanged(object sender, EventArgs e) { diffuseLightColor[2] = (float)numericLight0Difuse_Blue.Value / 100; GlControl1.Invalidate(); }

        private void numericLight0Specular_Red_ValueChanged(object sender, EventArgs e) { specularLightColor[0] = (float)numericLight0Specular_Red.Value / 100; GlControl1.Invalidate(); }
        private void numericLight0Specular_Green_ValueChanged(object sender, EventArgs e) { specularLightColor[1] = (float)numericLight0Specular_Green.Value / 100; GlControl1.Invalidate(); }
        private void numericLight0Specular_Blue_ValueChanged(object sender, EventArgs e) { specularLightColor[2] = (float)numericLight0Specular_Blue.Value / 100; GlControl1.Invalidate(); }

        private void label19_Click(object sender, EventArgs e) { }
        private void label20_Click(object sender, EventArgs e) { }
        private void label21_Click(object sender, EventArgs e) { }
        private void label22_Click(object sender, EventArgs e) { }
        private void label23_Click(object sender, EventArgs e) { }
        private void label24_Click(object sender, EventArgs e) { }
        private void label25_Click(object sender, EventArgs e) { }


        // Pozitia initiala a camerei in spatiul 3D
        private int cameraPosX = 100, cameraPosY = 100, cameraPosZ = 50;

        // Retine ultima pozitie a mouse-ului pentru rotatie
        private Point lastMousePosition;

        // Campul vizual al camerei
        private float fieldOfView = 1.04f;

        // Flag-uri pentru tipul de rotatie activ
        private bool enable2DRotation;      // Rotatie doar pe axa
        private bool enable3DRotation;      // Rotatie libera 3D (pe mai multe axe)
        private bool isMousePressed;        // Verifica daca butonul mouse-ului este apasat
        private bool showCoordinateAxes = true;  // Controleaza afisarea axelor X, Y, Z


        // Modul de randare
        private string cubeRenderMode = "OFF";


        // Activeaza sau dezactiveaza toate luminile
        private bool masterLightSwitch = true;

        // Sursa de lumina 0: Lumina ambientala 
        private bool ambientLightActive = true;                          // Pornit/Oprit
        private float[] ambientLightColor = { 0.2f, 0.2f, 0.2f, 1.0f }; // Culoare gri deschis 
        private float[] ambientLightPos = { 0.0f, 0.0f, 0.0f, 1.0f };   // Pozitia in spatiu 

        // Sursa de lumina 1: Lumina difuza 
        private bool diffuseLightActive = true;                          // Pornit/Oprit
        private float[] diffuseLightColor = { 1.0f, 1.0f, 0.8f, 1.0f }; // Culoare galben deschis
        private float[] diffuseLightPos = { 0.0f, 0.0f, 0.0f, 1.0f };   // Pozitia in spatiu

        //Sursa de lumina 2: Lumina speculara
        private bool specularLightActive = true;                         // Pornit/Oprit
        private float[] specularLightColor = { 1.0f, 1.0f, 1.0f, 1.0f }; // Culoare alba 
        private float[] specularLightPos = { 0.0f, 0.0f, 0.0f, 1.0f };  // Pozitia in spatiu

        // Culoare neagra folosita pentru a dezactiva componentele de lumina
        private float[] blackColor = { 0.0f, 0.0f, 0.0f, 1.0f };

        public Form1()
        {
            // Constructor 
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // se apeleaza cand formularul se incarca

            // Seteaza valorile initiale pentru controalele numerice ale camerei
            numericXeye.Value = cameraPosX;      // Pozitia X
            numericYeye.Value = cameraPosY;      // Pozitia Y
            numericZeye.Value = cameraPosZ;      // Pozitia Z
            numericCameraDepth.Value = (int)fieldOfView;  // Distanta camerei



            ConfigureTrackBarRange(trackLight0PositionX);  // Lumina 0 - axa X
            ConfigureTrackBarRange(trackLight0PositionY);  // Lumina 0 - axa Y
            ConfigureTrackBarRange(trackLight0PositionZ);  // Lumina 0 - axa Z
            ConfigureTrackBarRange(trackBar3);             // Lumina 1 - axa X
            ConfigureTrackBarRange(trackBar2);             // Lumina 1 - axa Y
            ConfigureTrackBarRange(trackBar1);             // Lumina 1 - axa Z
            ConfigureTrackBarRange(trackBar6);             // Lumina 2 - axa X
            ConfigureTrackBarRange(trackBar5);             // Lumina 2 - axa Y
            ConfigureTrackBarRange(trackBar4);             // Lumina 2 - axa Z

            // Setam pozitiile initiale pentru sursa de lumina 0 
            trackLight0PositionX.Value = -50;  // Stanga
            trackLight0PositionY.Value = 50;   // Sus
            trackLight0PositionZ.Value = -50;  // Spate

            // Setam pozitiile initiale pentru sursa de lumina 1 
            trackBar3.Value = 60;   // Dreapta
            trackBar2.Value = 50;   // Sus
            trackBar1.Value = 60;   // Fata

            // Setam pozitiile initiale pentru sursa de lumina 2
            trackBar6.Value = -40;  // Stanga
            trackBar5.Value = 80;   // Foarte sus
            trackBar4.Value = 40;   // In fata

            // Actualizam textele butoanelor in functie de starea lor initiala
            btnLights.Text = masterLightSwitch ? "Iluminare ON" : "Iluminare OFF";
            btnLight0.Text = ambientLightActive ? "Ambient ON" : "Ambient OFF";
            btnLight1.Text = diffuseLightActive ? "Difuza ON" : "Difuza OFF";
            btnLight2.Text = specularLightActive ? "Speculara ON" : "Speculara OFF";
            btnMouseControl2D.Text = enable2DRotation ? "2D ON" : "2D OFF";
            btnMouseControl3D.Text = enable3DRotation ? "3D ON" : "3D OFF";
            btnShowAxes.Text = showCoordinateAxes ? "Axe Oxyz ON" : "Axe Oxyz OFF";

            // Activam contextul OpenGL si actualizam scena
            GlControl1.MakeCurrent();
            GlControl1.Invalidate();     // Marcheaza controlul pentru redesenare
            GlControl1.Update();         // Forteaza o actualizare imediata

            // Actualizam pozitiile luminilor in functie de valorile trackbar-urilor
            RefreshLightPositions();
        }

        private void ConfigureTrackBarRange(TrackBar tb)
        {
            // Configureaza limitele si comportamentul unui TrackBar
            tb.Minimum = -150;        // Valoarea minima (stanga sau jos)
            tb.Maximum = 150;         // Valoarea maxima (dreapta sau sus)
            tb.TickFrequency = 10;    // Distanta intre liniile de pe bara
            tb.SmallChange = 5;       // Cand apasam sagetile, se schimba cu 5
            tb.LargeChange = 20;      // Cand tragem cursorul, se schimba cu 20
        }

        private void RefreshLightPositions()
        {
            // Actualizare pozitii pentru lumina 0 
            ambientLightPos[0] = trackLight0PositionX.Value;  // Coordonata X
            ambientLightPos[1] = trackLight0PositionY.Value;  // Coordonata Y
            ambientLightPos[2] = trackLight0PositionZ.Value;  // Coordonata Z

            // Actualizare pozitii pentru lumina 1 
            diffuseLightPos[0] = trackBar3.Value;  // Coordonata X
            diffuseLightPos[1] = trackBar2.Value;  // Coordonata Y
            diffuseLightPos[2] = trackBar1.Value;  // Coordonata Z

            // Actualizare pozitii pentru lumina 2 
            specularLightPos[0] = trackBar6.Value;  // Coordonata X
            specularLightPos[1] = trackBar5.Value;  // Coordonata Y
            specularLightPos[2] = trackBar4.Value;  // Coordonata Z
        }

        private void GlControl1_Paint(object sender, PaintEventArgs e)
        {
            // Curatam ecranul - stergem tot ce era desenat inainte
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            // Setam culoarea de fundal (gri inchis)
            GL.ClearColor(0.15f, 0.15f, 0.15f, 1.0f);

            // Cream o matrice de perspectiva (cum vede camera scena 3D)
            // Parametri: unghi vedere, aspect ratio (4:3), distanta minima, distanta maxima
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(fieldOfView, 4 / 3f, 1, 10000);

            // Cream o matrice pentru pozitia camerei
            // Parametri: unde e camera (cameraPosX, Y, Z), unde se uita (0,0,0)
            Matrix4 lookat = Matrix4.LookAt(cameraPosX, cameraPosY, cameraPosZ, 0, 0, 0, 0, 1, 0);

            // Setam matricea de proiectie (cum se proiecteaza 3D pe ecranul 2D)
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();              // Resetam matricea
            GL.LoadMatrix(ref perspective);  // Aplicam perspectiva

            // Setam matricea de model-view 
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();           // Resetam matricea
            GL.LoadMatrix(ref lookat);   // Aplicam pozitia camerei

            // Setam dimensiunea zonei de desenare la dimensiunea controlului
            GL.Viewport(0, 0, GlControl1.Width, GlControl1.Height);

            GL.Enable(EnableCap.DepthTest);

            // Normalizam vectorii pentru ca iluminarea sa functioneze corect
            GL.Enable(EnableCap.Normalize);

            // Setam modelul de iluminare pentru vizualizare locala 
            GL.LightModel(LightModelParameter.LightModelLocalViewer, 1.0f);

            // Verificam daca sistemul de iluminare este activ
            if (masterLightSwitch)
            {
                // Activam iluminarea OpenGL
                GL.Enable(EnableCap.Lighting);

                // Activam colorarea materialelor 
                GL.Enable(EnableCap.ColorMaterial);

                // Specificam ce componente ale luminii vor fi afectate de culoare
                GL.ColorMaterial(MaterialFace.Front, ColorMaterialParameter.AmbientAndDiffuse);

                // Configurare lumina 0 
                if (ambientLightActive)
                {
                    GL.Enable(EnableCap.Light0);  // Pornim lumina 0

                    // Setam pozitia luminii in spatiu
                    GL.Light(LightName.Light0, LightParameter.Position, ambientLightPos);

                    // Setam componenta ambientala
                    GL.Light(LightName.Light0, LightParameter.Ambient, ambientLightColor);

                    // Dezactivam componenta difuza 
                    GL.Light(LightName.Light0, LightParameter.Diffuse, blackColor);

                    // Dezactivam componenta speculara 
                    GL.Light(LightName.Light0, LightParameter.Specular, blackColor);

                    // Desenam un cub mic rosu la pozitia luminii 
                    RenderLightMarker(ambientLightPos, Color.Red);
                }
                else
                {
                    // Daca lumina este oprita, o dezactivam
                    GL.Disable(EnableCap.Light0);
                }

                // configurare lumina 1
                if (diffuseLightActive)
                {
                    GL.Enable(EnableCap.Light1);  // Pornim lumina 1

                    // Setam pozitia luminii
                    GL.Light(LightName.Light1, LightParameter.Position, diffuseLightPos);

                    // Setam componenta difuza
                    GL.Light(LightName.Light1, LightParameter.Diffuse, diffuseLightColor);

                    // Dezactivam componenta ambientala
                    GL.Light(LightName.Light1, LightParameter.Ambient, blackColor);

                    // Adaugam o componenta speculara slaba
                    GL.Light(LightName.Light1, LightParameter.Specular, new float[] { 0.2f, 0.2f, 0.2f, 1.0f });

                    // Desenam marker galben
                    RenderLightMarker(diffuseLightPos, Color.Yellow);
                }
                else
                {
                    GL.Disable(EnableCap.Light1);
                }

                // configurare lumina 2 
                if (specularLightActive)
                {
                    GL.Enable(EnableCap.Light2);  // Pornim lumina 2

                    // Setam pozitia luminii
                    GL.Light(LightName.Light2, LightParameter.Position, specularLightPos);

                    // Setam componenta speculara
                    GL.Light(LightName.Light2, LightParameter.Specular, specularLightColor);

                    // Dezactivam componenta ambientala
                    GL.Light(LightName.Light2, LightParameter.Ambient, blackColor);

                    // Adaugam o componenta difuza slaba
                    GL.Light(LightName.Light2, LightParameter.Diffuse, new float[] { 0.1f, 0.1f, 0.1f, 1.0f });

                    // Desenam marker albastru
                    RenderLightMarker(specularLightPos, Color.DeepSkyBlue);
                }
                else
                {
                    GL.Disable(EnableCap.Light2);
                }
            }
            else
            {
                // Daca sistemul de iluminare e oprit, dezactivam tot
                GL.Disable(EnableCap.Lighting);
            }


            // Daca rotatia 2D este activa, rotim doar pe axa Y
            if (enable2DRotation)
                GL.Rotate(lastMousePosition.X, 0, 1, 0);

            // Daca rotatia 3D este activa, rotim pe mai multe axe
            if (enable3DRotation)
                GL.Rotate(lastMousePosition.X, 0, 1, 1);

            // Desenam axele de coordonate daca sunt activate
            if (showCoordinateAxes)
                DrawCoordinateAxes();


            // Setam componenta speculara 
            GL.Material(MaterialFace.Front, MaterialParameter.Specular, new float[] { 1.0f, 1.0f, 1.0f, 1.0f });

            // Setam "shininess" 
            GL.Material(MaterialFace.Front, MaterialParameter.Shininess, 40.0f);

            // Desenam cubul daca este activat
            if (cubeRenderMode == "QUADS" || cubeRenderMode == "TRIANGLES")
            {
                GL.PushMatrix();                        // Salvam starea curenta
                GL.Translate(50.0f, 15.0f, 50.0f);     // Mutam cubul la pozitia (50, 15, 50)
                DrawSubdividedCube(15.0f);             // Desenam cubul cu raza 15
                GL.PopMatrix();                         // Restauram starea
            }

            // Facem swap la buffere - afisam ce am desenat
            GlControl1.SwapBuffers();
        }

        private void RenderLightMarker(float[] position, Color markerColor)
        {
            GL.PushMatrix();
            GL.Translate(position[0], position[1], position[2]);
            GL.Disable(EnableCap.Lighting);
            GL.Color3(markerColor);

            float cubeSize = 2.0f;
            GL.Begin(PrimitiveType.Quads);

            GL.Vertex3(-cubeSize, -cubeSize, cubeSize); GL.Vertex3(cubeSize, -cubeSize, cubeSize);
            GL.Vertex3(cubeSize, cubeSize, cubeSize); GL.Vertex3(-cubeSize, cubeSize, cubeSize);

            GL.Vertex3(-cubeSize, -cubeSize, -cubeSize); GL.Vertex3(-cubeSize, cubeSize, -cubeSize);
            GL.Vertex3(cubeSize, cubeSize, -cubeSize); GL.Vertex3(cubeSize, -cubeSize, -cubeSize);

            GL.Vertex3(-cubeSize, cubeSize, -cubeSize); GL.Vertex3(-cubeSize, cubeSize, cubeSize);
            GL.Vertex3(cubeSize, cubeSize, cubeSize); GL.Vertex3(cubeSize, cubeSize, -cubeSize);

            GL.Vertex3(-cubeSize, -cubeSize, -cubeSize); GL.Vertex3(cubeSize, -cubeSize, -cubeSize);
            GL.Vertex3(cubeSize, -cubeSize, cubeSize); GL.Vertex3(-cubeSize, -cubeSize, cubeSize);

            GL.Vertex3(cubeSize, -cubeSize, -cubeSize); GL.Vertex3(cubeSize, cubeSize, -cubeSize);
            GL.Vertex3(cubeSize, cubeSize, cubeSize); GL.Vertex3(cubeSize, -cubeSize, cubeSize);

            GL.Vertex3(-cubeSize, -cubeSize, -cubeSize); GL.Vertex3(-cubeSize, -cubeSize, cubeSize);
            GL.Vertex3(-cubeSize, cubeSize, cubeSize); GL.Vertex3(-cubeSize, cubeSize, -cubeSize);

            GL.End();

            if (masterLightSwitch) GL.Enable(EnableCap.Lighting);
            GL.PopMatrix();
        }

        private void DrawSubdividedCube(float radius)
        {
            float subdivisionStep = radius / 10.0f;
            float r = radius;

            // --- Fata 1 (+Z) Rosu ---
            GL.Color3(Color.Crimson);
            GL.Normal3(0.0f, 0.0f, 1.0f);
            for (float y = -r; y < r; y += subdivisionStep)
            {
                for (float x = -r; x < r; x += subdivisionStep)
                {
                    GL.Begin(PrimitiveType.Quads);
                    GL.Vertex3(x, y, r); GL.Vertex3(x + subdivisionStep, y, r);
                    GL.Vertex3(x + subdivisionStep, y + subdivisionStep, r); GL.Vertex3(x, y + subdivisionStep, r);
                    GL.End();
                }
            }

            // --- Fata 2 (-Z) Rosu Inchis ---
            GL.Color3(Color.DarkRed);
            GL.Normal3(0.0f, 0.0f, -1.0f);
            for (float y = -r; y < r; y += subdivisionStep)
            {
                for (float x = -r; x < r; x += subdivisionStep)
                {
                    GL.Begin(PrimitiveType.Quads);
                    GL.Vertex3(x + subdivisionStep, y, -r); GL.Vertex3(x, y, -r);
                    GL.Vertex3(x, y + subdivisionStep, -r); GL.Vertex3(x + subdivisionStep, y + subdivisionStep, -r);
                    GL.End();
                }
            }

            // --- Fata 3 (+Y) Verde ---
            GL.Color3(Color.ForestGreen);
            GL.Normal3(0.0f, 1.0f, 0.0f);
            for (float z = -r; z < r; z += subdivisionStep)
            {
                for (float x = -r; x < r; x += subdivisionStep)
                {
                    GL.Begin(PrimitiveType.Quads);
                    GL.Vertex3(x, r, z + subdivisionStep); GL.Vertex3(x + subdivisionStep, r, z + subdivisionStep);
                    GL.Vertex3(x + subdivisionStep, r, z); GL.Vertex3(x, r, z);
                    GL.End();
                }
            }

            // --- Fata 4 (-Y) Verde Inchis ---
            GL.Color3(Color.DarkGreen);
            GL.Normal3(0.0f, -1.0f, 0.0f);
            for (float z = -r; z < r; z += subdivisionStep)
            {
                for (float x = -r; x < r; x += subdivisionStep)
                {
                    GL.Begin(PrimitiveType.Quads);
                    GL.Vertex3(x, -r, z); GL.Vertex3(x + subdivisionStep, -r, z);
                    GL.Vertex3(x + subdivisionStep, -r, z + subdivisionStep); GL.Vertex3(x, -r, z + subdivisionStep);
                    GL.End();
                }
            }

            // --- Fata 5 (+X) Albastru ---
            GL.Color3(Color.RoyalBlue);
            GL.Normal3(1.0f, 0.0f, 0.0f);
            for (float y = -r; y < r; y += subdivisionStep)
            {
                for (float z = -r; z < r; z += subdivisionStep)
                {
                    GL.Begin(PrimitiveType.Quads);
                    GL.Vertex3(r, y, z); GL.Vertex3(r, y, z + subdivisionStep);
                    GL.Vertex3(r, y + subdivisionStep, z + subdivisionStep); GL.Vertex3(r, y + subdivisionStep, z);
                    GL.End();
                }
            }

            // --- Fata 6 (-X) Albastru Inchis ---
            GL.Color3(Color.Navy);
            GL.Normal3(-1.0f, 0.0f, 0.0f);
            for (float y = -r; y < r; y += subdivisionStep)
            {
                for (float z = -r; z < r; z += subdivisionStep)
                {
                    GL.Begin(PrimitiveType.Quads);
                    GL.Vertex3(-r, y, z + subdivisionStep); GL.Vertex3(-r, y, z);
                    GL.Vertex3(-r, y + subdivisionStep, z); GL.Vertex3(-r, y + subdivisionStep, z + subdivisionStep);
                    GL.End();
                }
            }
        }

        private void DrawCoordinateAxes()
        {
            GL.Disable(EnableCap.Lighting);
            GL.LineWidth(2.0f);
            GL.Begin(PrimitiveType.Lines);

            // X - Rosu
            GL.Color3(Color.Red); GL.Vertex3(0, 0, 0); GL.Vertex3(150, 0, 0);
            // Y - Galben
            GL.Color3(Color.Yellow); GL.Vertex3(0, 0, 0); GL.Vertex3(0, 150, 0);
            // Z - Verde
            GL.Color3(Color.Green); GL.Vertex3(0, 0, 0); GL.Vertex3(0, 0, 150);

            GL.End();
            GL.LineWidth(1.0f);

            if (masterLightSwitch) GL.Enable(EnableCap.Lighting);
        }

        private void btnLights_Click(object sender, EventArgs e)
        {
            masterLightSwitch = !masterLightSwitch;
            btnLights.Text = masterLightSwitch ? "Iluminare ON" : "Iluminare OFF";
            GlControl1.Invalidate();
        }

        private void btnLightsNo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Max lights: " + GL.GetInteger(GetPName.MaxLights));
        }

        private void btnResetObjects_Click(object sender, EventArgs e)
        {
            UpdateCubeMode("OFF");
            GlControl1.Invalidate();
        }

        private void btnLight0_Click(object sender, EventArgs e)
        {
            ambientLightActive = !ambientLightActive;
            btnLight0.Text = ambientLightActive ? "Ambient ON" : "Ambient OFF";
            GlControl1.Invalidate();
        }

        private void trackLight0PositionX_Scroll(object sender, EventArgs e)
        {
            RefreshLightPositions();
            GlControl1.Invalidate();
        }

        private void trackLight0PositionY_Scroll(object sender, EventArgs e)
        {
            RefreshLightPositions();
            GlControl1.Invalidate();
        }

        private void trackLight0PositionZ_Scroll(object sender, EventArgs e)
        {
            RefreshLightPositions();
            GlControl1.Invalidate();
        }

        private void btnLight1_Click(object sender, EventArgs e)
        {
            diffuseLightActive = !diffuseLightActive;
            if (sender is Button btn) btn.Text = diffuseLightActive ? "Difuza ON" : "Difuza OFF";
            GlControl1.Invalidate();
        }

        private void trackBar3_Scroll(object sender, EventArgs e) { RefreshLightPositions(); GlControl1.Invalidate(); }
        private void trackBar2_Scroll(object sender, EventArgs e) { RefreshLightPositions(); GlControl1.Invalidate(); }
        private void trackBar1_Scroll(object sender, EventArgs e) { RefreshLightPositions(); GlControl1.Invalidate(); }
        private void btnLight1_Click_1(object sender, EventArgs e) { btnLight1_Click(sender, e); }

        private void btnLight2_Click(object sender, EventArgs e)
        {
            specularLightActive = !specularLightActive;
            if (sender is Button btn) btn.Text = specularLightActive ? "Speculara ON" : "Speculara OFF";
            GlControl1.Invalidate();
        }

        private void trackBar6_Scroll(object sender, EventArgs e) { RefreshLightPositions(); GlControl1.Invalidate(); }
        private void trackBar5_Scroll(object sender, EventArgs e) { RefreshLightPositions(); GlControl1.Invalidate(); }
        private void trackBar4_Scroll(object sender, EventArgs e) { RefreshLightPositions(); GlControl1.Invalidate(); }
        private void btnLight2_Click_1(object sender, EventArgs e) { btnLight2_Click(sender, e); }

        private void btnLight0Reset_Click(object sender, EventArgs e)
        {
            trackLight0PositionX.Value = 0; trackLight0PositionY.Value = 0; trackLight0PositionZ.Value = 0;
            trackBar3.Value = 60; trackBar2.Value = 20; trackBar1.Value = 0;
            trackBar6.Value = 0; trackBar5.Value = 60; trackBar4.Value = 20;
            RefreshLightPositions();
            GlControl1.Invalidate();
        }

        private void Toggle2DMouseControl(bool state)
        {
            enable2DRotation = state;
            btnMouseControl2D.Text = state ? "2D ON" : "2D OFF";
        }

        private void Toggle3DMouseControl(bool state)
        {
            enable3DRotation = state;
            btnMouseControl3D.Text = state ? "3D ON" : "3D OFF";
        }

        private void btnMouseControl2D_Click(object sender, EventArgs e)
        {
            if (enable2DRotation) Toggle2DMouseControl(false);
            else { Toggle3DMouseControl(false); Toggle2DMouseControl(true); }
        }

        private void btnMouseControl3D_Click(object sender, EventArgs e)
        {
            if (enable3DRotation) Toggle3DMouseControl(false);
            else { Toggle2DMouseControl(false); Toggle3DMouseControl(true); }
        }

        private void GlControl1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMousePressed)
            {
                lastMousePosition = new Point(e.X, e.Y);
                GlControl1.Invalidate();
            }
        }

        private void GlControl1_MouseDown(object sender, MouseEventArgs e) { isMousePressed = true; }
        private void GlControl1_MouseUp(object sender, MouseEventArgs e) { isMousePressed = false; }

        private void numericCameraDepth_ValueChanged(object sender, EventArgs e)
        {
            fieldOfView = 1 + ((float)numericCameraDepth.Value) * 0.1f;
            GlControl1.Invalidate();
        }

        private void ToggleAxesVisibility(bool visible)
        {
            showCoordinateAxes = visible;
            btnShowAxes.Text = visible ? "Axe Oxyz ON" : "Axe Oxyz OFF";
        }

        private void btnShowAxes_Click(object sender, EventArgs e)
        {
            ToggleAxesVisibility(!showCoordinateAxes);
            GlControl1.Invalidate();
        }


    }
}