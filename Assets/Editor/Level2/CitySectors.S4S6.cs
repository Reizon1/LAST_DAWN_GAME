using System.Collections.Generic;
using System.IO;
using LastDawn.Cinematics;
using LastDawn.Hazards;
using LastDawn.Interaction;
using LastDawn.UI;
using UnityEditor;
using UnityEngine;
using Ctx = LastDawn.EditorTools.Level2.Level2Builder.Context;

namespace LastDawn.EditorTools.Level2
{
    public static partial class CitySectors
    {
        const float LedgeX = 438f, LedgeTop = 3.6f;

        /// <summary>
        /// Sector 4 — Acceso a la autopista. Exploración tranquila, tres Slim juntos entre vehículos, dos Bat a distintas
        /// alturas, huecos en la carretera (abismos), un derrumbe peligroso y otro ambiental que bloquea el paso, la rampa
        /// metálica cooperativa (alternativa: el túnel bajo el desnivel y los escalones de escombros), la vista de la
        /// autopista y la rampa de concreto que sube a la carretera elevada.
        /// </summary>
        static void Sector4(Ctx c, Transform s)
        {
            var env = Sub(s, "Environment");
            var plat = Sub(s, "Platforms");
            var obs = Sub(s, "Obstacles");
            var enemies = Sub(s, "Enemies");
            var hazards = Sub(s, "Hazards");
            var inter = Sub(s, "Ramp Interaction");

            CityKit.Ground(env, "Suelo_A", 356f, 404f, 0f, 8f, 0);
            CityKit.Ground(env, "Suelo_B", 407f, 411f, 0f, 8f, 2);
            CityKit.Ground(env, "Suelo_C", 413.5f, 456.5f, 0f, 8f, 4);
            CityKit.KillZone(hazards, "Abismo_Huecos_Carretera", 403f, 414.5f, -4f);
            CityKit.Fill(env, "Hueco_Oscuro", 404f, -8f, 413.5f, -0.5f, new Color32(20, 12, 14, 255), CityKit.LayerGround, -6);

            // Tramo 1: exploración inicial.
            CityKit.Piece(env, "S1_FG_11", 359.5f, 0f, CityKit.LayerProps, -3);
            CityKit.Obstacle(obs, "S1_FG_01", 364f, 0f, new Vector2(3.5f, 1.05f));
            CityKit.Piece(env, "S1_PG_30", 368.5f, 0f, CityKit.LayerProps, -2);

            // Tramo 2: tres Slim juntos alrededor de vehículos abandonados.
            CityKit.Obstacle(obs, "S2_PG_39", 373f, 0f, new Vector2(3.8f, 1.25f));
            CityKit.Obstacle(obs, "S1_FG_02", 387f, 0f, new Vector2(4f, 1.15f), CityKit.LayerProps, 2, true);
            Encounter(enemies, "S4_Encuentro_Tres_Slim", 368f,
                Slime(c, enemies, 377f, 0f, "Slime_A"), Slime(c, enemies, 380f, 0f, "Slime_B"), Slime(c, enemies, 383.2f, 0f, "Slime_C"));

            // Tramo 3: dos Bat, uno en una estructura elevada superior y otro bajo el pórtico de señales.
            CityKit.PieceTop(env, "S1_PG_12", 397.5f, 7.2f, CityKit.LayerProps, -1);
            CityKit.Piece(env, "S1_FG_22", 394f, 0f, CityKit.LayerNear, 4);
            Encounter(enemies, "S4_Encuentro_Dos_Bat", 389f, Bat(c, enemies, 397.5f, 5.6f, "Bat_Superior"), Bat(c, enemies, 393.4f, 2.7f, "Bat_Inferior"));

            // Tramo 4: huecos, derrumbe peligroso y derrumbe ambiental.
            CityKit.PieceTop(env, "S1_PG_16", 417f, 8.8f, CityKit.LayerProps, -1);
            CityKit.PieceTop(env, "S1_PG_15", 423.5f, 8.8f, CityKit.LayerProps, -1);
            Debris(c, hazards, "Derrumbe_Peligroso", 417f, 7.4f, 0f, 414.5f, true, "S3_PG_33", new Vector2(1.6f, 0.9f));
            Debris(c, hazards, "Derrumbe_Bloquea_Paso", 423.5f, 7.6f, 0f, 419.5f, false, "S2_PG_66", new Vector2(1.6f, 3.2f));
            CityKit.Platform(plat, "S1_PG_11", 421.2f, 2.2f);
            CityKit.Platform(plat, "S2_PG_19", 425.8f, 4f);
            CityKit.Piece(env, "S1_PG_28", 409f, 0f, CityKit.LayerProps, 1);

            // Cooperación: rampa metálica desde el desnivel (y = 3,6). Ruta alternativa: túnel y escalones de escombros.
            CityKit.Solid(plat, "Desnivel_Losa", LedgeX, LedgeTop - 0.6f, 452f, LedgeTop);
            for (var x = LedgeX; x < 452f; x += 3f)
                CityKit.PieceTop(plat, "S1_PG_10", x + 1.5f, LedgeTop + 0.05f, CityKit.LayerProps, 1);
            CityKit.Fill(plat, "Desnivel_Muro", LedgeX - 0.4f, 0f, LedgeX, LedgeTop - 0.6f, CityKit.DeckUnderside, CityKit.LayerProps, -1);
            CityKit.Piece(plat, "S1_PG_18", LedgeX + 1f, 0f, CityKit.LayerProps, -2);
            CityKit.Piece(plat, "S1_PG_18", 449f, 0f, CityKit.LayerProps, -2);
            CityKit.Obstacle(obs, "S3_PG_57", 453.2f, 0f, new Vector2(1.2f, 1.2f));
            CityKit.Obstacle(obs, "S3_PG_60", 455f, 0f, new Vector2(1.4f, 2.4f));
            CityKit.Ground(env, "Nivel_Superior", 456.5f, CityLayout.Sectors[3].XEnd, LedgeTop, 12f, 1);
            MetalRamp(c, inter);

            // Exploración posterior y revelación de la autopista destruida.
            CityKit.Piece(env, "S1_FG_02", 460f, LedgeTop, CityKit.LayerNear, 2, false, new Color(0.75f, 0.62f, 0.6f));
            CityKit.Piece(env, "S1_FG_19", 465f, LedgeTop, CityKit.LayerNear, 3);
            CityKit.Piece(env, "S1_FG_11", 468.5f, LedgeTop, CityKit.LayerProps, -3);

            // Rampa de concreto hacia la autopista elevada (y = 7).
            CityKit.Solid(plat, "Rampa_Concreto_1", 472f, 3f, 474.6f, 4.8f);
            CityKit.Solid(plat, "Rampa_Concreto_2", 474.6f, 3f, 477f, 6f);
            CityKit.PieceTop(plat, "S3_PG_16", 473.3f, 4.95f, CityKit.LayerProps, 2);
            CityKit.PieceTop(plat, "S3_PG_14", 475.8f, 6.15f, CityKit.LayerProps, 2);
            BurningBarrel(env, 370f, 0f);
            BurningBarrel(env, 431f, 0f);
        }

        static FallingDebris Debris(Ctx c, Transform parent, string name, float x, float startY, float floorY, float triggerX,
            bool dangerous, string piece, Vector2 size)
        {
            var go = new GameObject(name) { layer = Layer.Ground };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, startY, 0f);
            CityKit.Piece(go.transform, piece, x, startY, CityKit.LayerProps, 6);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = size;
            box.offset = new Vector2(0f, size.y * 0.5f);
            var marker = CityKit.Fill(parent, name + "_Marca", x - size.x * 0.5f, floorY, x + size.x * 0.5f, floorY + 0.12f,
                new Color(1f, 0.3f, 0.2f, 0.8f), "Effects", 0);
            marker.sprite = EnsureLandingMarkSprite();
            marker.size = new Vector2(size.x + 0.35f, 0.28f);
            marker.transform.position = new Vector3(x, floorY + 0.14f, 0f);
            var warning = Warning(c, go.transform, null, new Vector2(x, startY + size.y * 0.6f), new Vector2(size.x + 1f, 1.2f), size.x + 1f, 0.2f);
            var debris = go.AddComponent<FallingDebris>();
            debris.Configure(c.Hazards, dangerous, triggerX, floorY, size, marker, box, warning, c.Impulse);
            return debris;
        }

        public static Sprite EnsureLandingMarkSprite()
        {
            const string path = "Assets/Art/Nivel2_Ciudad/FX/FX_Marca_Derrumbe.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null) return sprite;
            var texture = new Texture2D(64, 16, TextureFormat.RGBA32, false);
            var pixels = new Color32[64 * 16];
            for (var y = 0; y < 16; y++)
            for (var x = 0; x < 64; x++)
            {
                var stripe = (x + y * 2) % 22 < 10;
                var worn = (x * 17 + y * 13) % 29 == 0;
                pixels[y * 64 + x] = stripe ? new Color32(255, 255, 255, worn ? (byte)90 : (byte)255) : new Color32(0, 0, 0, 0);
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 32f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>Rampa metálica abatible: bisagra en el borde del desnivel; los dos juntos la bajan hasta apoyarla en la calle.</summary>
        static void MetalRamp(Ctx c, Transform parent)
        {
            const float length = 7.4f;
            var root = new GameObject("Rampa_Metalica");
            root.transform.SetParent(parent, false);
            var hinge = new GameObject("Bisagra") { layer = Layer.Ground };
            hinge.transform.SetParent(root.transform, false);
            hinge.transform.position = new Vector3(LedgeX, LedgeTop, 0f);
            var box = hinge.AddComponent<BoxCollider2D>();
            box.size = new Vector2(length, 0.35f);
            // Desplegada, el eje local +y apunta hacia abajo: la caja queda bajo la línea de la superficie.
            box.offset = new Vector2(length * 0.5f, 0.175f);
            hinge.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            for (var i = 0; i < 3; i++)
            {
                var sr = CityKit.Piece(hinge.transform, "S1_PG_12", 0f, 0f, CityKit.LayerProps, 4, false, new Color(0.85f, 0.8f, 0.78f), "Tramo_" + (i + 1));
                // Volteada en vertical: con el giro de la rampa desplegada, su tablero queda arriba, sobre la superficie.
                sr.flipY = true;
                sr.transform.localPosition = new Vector3(1.3f + i * 2.45f, 0f, 0f);
            }
            // Ángulos: 100° = levantada (casi vertical); 209° = apoyada en la calle (pendiente de ~29°).
            var motion = hinge.AddComponent<DrivenMotion>();
            motion.Configure(new[] { Vector2.zero }, 100f, 209f);
            hinge.transform.rotation = Quaternion.Euler(0f, 0f, 100f);
            // El puesto está delante del pie de la rampa (x = 431,5): la rampa baja frente a los dos y suben por ella sin
            // quedar atrapados debajo de la pendiente.
            const float stationX = LedgeX - 8.4f;
            var station = Station(root.transform, "Desplegar_Rampa", stationX, 0f, 2.8f, 2f);
            var mech = root.AddComponent<CoopDriveMechanism>();
            mech.Configure(new List<Interactable> { station }, motion, c.Mechanisms.rampDeployDuration, false);
            Builders.CoopBuilder.ProgressBar(root.transform, mech, new Vector3(stationX, 2.6f, 0f), 2.4f);
        }

        /// <summary>
        /// Sector 5 — Autopista destruida (calzada en y = 7, abismo debajo). Slim escalonados (uno oculto tras un
        /// automóvil y dos más), tramos separados por grandes huecos con vehículos como plataformas, Bat individual y
        /// después dos, combate entre barreras, un tramo que cede, y el gran derrumbe final con la primera aparición de Alfa.
        /// </summary>
        static void Sector5(Ctx c, Transform s)
        {
            var env = Sub(s, "Environment");
            var plat = Sub(s, "Platforms");
            var obs = Sub(s, "Obstacles");
            var enemies = Sub(s, "Enemies");
            var hazards = Sub(s, "Collapse Systems");
            const float y = CityLayout.DeckY;

            void Deck(string name, float x0, float x1, float top = y, int seed = 0)
            {
                CityKit.Ground(env, name, x0, x1, top, 1.6f, seed);
                CityKit.Fill(env, name + "_Bajo", x0 + 0.2f, top - 2.6f, x1 - 0.2f, top - 1.6f, CityKit.DeckUnderside, CityKit.LayerGround, -6);
            }

            Deck("Calzada_1", 477f, 492f, y, 0);
            Deck("Calzada_2", 493.6f, 520f, y, 2);
            Deck("Fragmento_3", 523f, 529f, y, 4);
            Deck("Fragmento_4", 531.5f, 536f, y + 1.2f, 1);
            Deck("Calzada_5", 538.5f, 556f, y, 3);
            Deck("Calzada_6", 558.5f, 577f, y, 0);
            Deck("Calzada_7", 579.5f, 586f, y, 2);
            CityKit.KillZone(hazards, "Abismo_Autopista", 477f, 598f, 1.5f);
            for (var x = 480f; x < 598f; x += 12f)
                CityKit.Piece(env, "S3_PG_21", x, y - 7.6f, CityKit.LayerProps, -8, false, new Color(0.65f, 0.52f, 0.52f));

            // Tramo 1: entrada (vehículos, camiones, barreras y un hueco pequeño).
            CityKit.Obstacle(obs, "S1_PG_30", 482f, y, new Vector2(1.6f, 0.9f));
            CityKit.Piece(env, "S1_FG_14", 486.5f, y, CityKit.LayerProps, -2);

            // Tramo 2: un Slim oculto tras un automóvil accidentado; después dos (de frente y lateral).
            CityKit.Piece(obs, "S1_FG_01", 497.4f, y - 0.1f, CityKit.LayerFront, 1, true, new Color(0.62f, 0.5f, 0.48f), "Automovil_Oculta_Slim");
            Encounter(enemies, "S5_Encuentro_Slim1", 489f, Slime(c, enemies, 497.4f, y));
            CityKit.Piece(obs, "S1_FG_03", 509.5f, y - 0.1f, CityKit.LayerFront, 1, false, new Color(0.58f, 0.46f, 0.44f), "Camion_Oculta_Slim");
            Encounter(enemies, "S5_Encuentro_Slim2y3", 503.5f, Slime(c, enemies, 516f, y, "Slime_Frente"), Slime(c, enemies, 510f, y, "Slime_Lateral"));

            // Tramo 3: grandes huecos, fragmentos separados, un vehículo volcado como plataforma.
            var overturned = CityKit.Obstacle(obs, "S2_PG_39", 526.9f, y, new Vector2(3.6f, 1.3f), CityKit.LayerProps, 2, false, "Vehiculo_Volcado");
            // Volcado: la imagen se voltea en vertical alrededor de su base, así que se sube su altura (y la colisión baja con ella).
            var carHeight = overturned.sprite.bounds.size.y;
            overturned.flipY = true;
            overturned.transform.position += new Vector3(0f, carHeight - 0.1f, 0f);
            var carBox = overturned.GetComponent<BoxCollider2D>();
            carBox.offset = new Vector2(0f, carBox.size.y * 0.5f - carHeight + 0.1f);
            CityKit.Piece(obs, "S2_PG_37", 534.8f, y + 1.2f, CityKit.LayerProps, 2);

            // Tramo 4: un Bat y después dos, en distintas alturas.
            CityKit.Piece(env, "S2_PG_41", 546.6f, y, CityKit.LayerNear, 4);
            Encounter(enemies, "S5_Encuentro_Bat1", 540f, Bat(c, enemies, 547.6f, y + 2.9f));
            CityKit.Piece(env, "S1_FG_22", 566f, y, CityKit.LayerNear, 4);
            CityKit.Piece(env, "S1_FG_19", 572.4f, y, CityKit.LayerNear, 4);
            CityKit.PieceTop(env, "S1_PG_13", 571.5f, y + 5.7f, CityKit.LayerProps, -1);
            // Se activan pasado el hueco (556-558,5): ningún picado mientras se salta un abismo.
            Encounter(enemies, "S5_Encuentro_Bat2y3", 559.5f, Bat(c, enemies, 565.4f, y + 2.6f, "Bat_Inferior"), Bat(c, enemies, 571.5f, y + 3.5f, "Bat_Superior"));

            // Tramo 5: combate estratégico entre barreras, un tramo que cede y una barrera que se desprende.
            CityKit.Obstacle(obs, "S1_PG_28", 561.5f, y, new Vector2(1.3f, 0.95f));
            CityKit.Obstacle(obs, "S1_PG_30", 574.5f, y, new Vector2(1.6f, 0.9f));
            WeightPlatform(c, hazards, "Calzada_Que_Cede", 578.25f, y, 2.4f);
            CityKit.PieceTop(env, "S1_PG_12", 572f, y + 6f, CityKit.LayerProps, -1);
            Debris(c, hazards, "Barrera_Se_Desprende", 572f, y + 5f, y, 569f, true, "S1_PG_29", new Vector2(1.5f, 0.9f));
            BurningBarrel(env, 553f, y);

            // El gran derrumbe comienza al llegar a la zona, sin interrumpir la cámara de juego.
            var segments = new List<CollapseChase.Segment>();
            var bounds = new[] { (579.5f, 586f), (586f, 590f), (590f, 594f), (594f, 598f) };
            for (var i = 0; i < bounds.Length; i++)
            {
                var (x0, x1) = bounds[i];
                var seg = CityKit.Group(hazards, $"Tramo_Derrumbe_{i + 1}");
                Transform visual;
                Collider2D solid;
                if (i == 0)
                {
                    // El primer tramo es la calzada 7 (ya construida): se reutiliza.
                    var deck = env.Find("Calzada_7");
                    env.Find("Calzada_7_Bajo").SetParent(deck, true);
                    deck.SetParent(seg, true);
                    visual = deck;
                    solid = deck.Find("Colision").GetComponent<Collider2D>();
                }
                else
                {
                    var deck = CityKit.Group(seg, "Calzada");
                    CityKit.Ground(deck, "Losa", x0, x1, y, 1.6f, i);
                    visual = deck;
                    solid = deck.GetComponentInChildren<Collider2D>();
                }
                var warning = Warning(c, seg, visual, new Vector2((x0 + x1) * 0.5f, y - 0.3f), new Vector2(x1 - x0, 0.9f), x1 - x0, 0.1f);
                segments.Add(new CollapseChase.Segment { solid = solid, visual = visual, warning = warning });
            }
            var silhouette = AlphaSilhouette(env, 612f, 1.2f);
            var chase = new GameObject("Gran_Derrumbe_Autopista").AddComponent<CollapseChase>();
            chase.transform.SetParent(hazards, false);
            chase.Configure(c.Hazards, 584f, segments, c.Impulse, silhouette);
            CityKit.Piece(env, "S3_PG_45", 597f, y - 0.8f, CityKit.LayerProps, 3);
        }

        /// <summary>Silueta de Alfa entre el polvo (primera aparición): un fotograma suyo, oscuro y grande, al fondo.</summary>
        static SpriteRenderer AlphaSilhouette(Transform parent, float x, float y)
        {
            var go = new GameObject("Silueta_Alfa");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, y, 0f);
            go.transform.localScale = new Vector3(2.5f, 2.5f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = CityArt.FirstFrame("Mimic", "idle_transformed");
            sr.flipX = true;
            sr.color = new Color(0f, 0f, 0f, 0f);
            sr.sortingLayerName = CityKit.LayerNear;
            sr.sortingOrder = 9;
            return sr;
        }

        /// <summary>
        /// Sector 6 — Alfa. Arena entre los restos de la autopista: los protagonistas caen desde la calzada rota (no hay
        /// vuelta atrás) y encuentran el cofre. Al acercarse se abre (OPENINIG), Alfa se muestra (IDLE OPEN) y empieza el
        /// combate; se transforma a mitad de vida y, al morir (DEATH), se cierra el nivel.
        /// </summary>
        static void Sector6(Ctx c, Transform s)
        {
            var arena = Sub(s, "Boss Arena");
            var bossRoot = Sub(s, "Alfa");
            var effects = Sub(s, "Boss Effects");
            var cine = Sub(s, "Cinematics");

            CityKit.Ground(arena, "Suelo_Arena", CityLayout.Sectors[5].XStart, CityLayout.WorldEnd + 2f, 0f, 8f, 3);
            CityKit.Solid(arena, "Pilar_Izquierdo", 596.5f, 0f, 598.5f, CityLayout.DeckY);
            CityKit.Fill(arena, "Pilar_Izquierdo_Visual", 596.5f, 0f, 598.5f, CityLayout.DeckY - 0.6f, CityKit.DeckUnderside, CityKit.LayerProps, -1);
            CityKit.Solid(arena, "Muro_Escombros_Derecho", CityLayout.ArenaMaxX + 0.5f, 0f, CityLayout.WorldEnd + 4f, 16f);
            CityKit.Piece(arena, "S3_PG_42", 626f, 0f, CityKit.LayerProps, 4, true);
            CityKit.Piece(arena, "S1_FG_04", 624.2f, 1.4f, CityKit.LayerProps, 5);
            CityKit.Piece(arena, "S3_PG_21", 604f, 0f, CityKit.LayerNear, 4, false, new Color(0.7f, 0.58f, 0.56f));
            CityKit.Piece(arena, "S3_PG_21", 620f, 0f, CityKit.LayerNear, 4, false, new Color(0.7f, 0.58f, 0.56f));
            CityKit.Piece(arena, "S1_PG_37", 612f, 8f, CityKit.LayerNear, 3, false, new Color(0.7f, 0.58f, 0.56f));
            CityKit.Piece(arena, "S1_FG_02", 608f, 0f, CityKit.LayerNear, 2, true, new Color(0.62f, 0.5f, 0.48f));
            CityKit.Piece(arena, "S1_FG_06", 601.5f, -0.4f, CityKit.LayerFront, 0, false, new Color(0.5f, 0.38f, 0.36f));
            CityKit.Piece(arena, "S1_FG_05", 622f, -0.4f, CityKit.LayerFront, 0, false, new Color(0.5f, 0.38f, 0.36f));
            BurningBarrel(effects, 600.4f, 0f);
            BurningBarrel(effects, 623.6f, 0f);
            Glow(effects, 612f, 4f, new Color(1f, 0.45f, 0.3f), 9f, 0.45f, true);

            var boss = CityFactory.BuildAlpha(bossRoot, CityLayout.AlphaX, 0f, CityLayout.ArenaMinX + 1.5f, CityLayout.ArenaMaxX - 1.5f);
            var bar = c.BossBar.AddComponent<BossHealthBar>();
            bar.Configure(boss.GetComponent<LastDawn.Combat.Health>(), c.BossBarFill);
            var encounter = new GameObject("Encuentro_Alfa").AddComponent<BossEncounter>();
            encounter.transform.SetParent(cine, false);
            encounter.Configure(boss, c.BossBar, c.Impulse, c.UI.Fader, c.UI.Title, c.Hud, c.Completion);
        }
    }
}
