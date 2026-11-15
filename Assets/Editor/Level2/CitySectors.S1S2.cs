using System.Collections.Generic;
using LastDawn.Interaction;
using UnityEngine;
using Ctx = LastDawn.EditorTools.Level2.Level2Builder.Context;

namespace LastDawn.EditorTools.Level2
{
    public static partial class CitySectors
    {
        /// <summary>
        /// Sector 1 — La superficie (sin enemigos). Salida del ascensor y panorámica (Level2Builder.BuildIntro), avenida
        /// con vehículos y escombros, zona de derrumbes con huecos (poco profundos: no son abismos) y plataformas
        /// improvisadas, y cerca del final la plataforma elevada a la que solo se llega ayudando al compañero (opcional:
        /// por debajo sigue la calle con un muro de escombros que se trepa solo).
        /// </summary>
        static void Sector1(Ctx c, Transform s)
        {
            var env = Sub(s, "Environment");
            var plat = Sub(s, "Platforms");
            var obs = Sub(s, "Obstacles");
            var inter = Sub(s, "Interactions");

            // Inicio: muro y la salida del hueco del ascensor.
            CityKit.Solid(env, "Muro_Inicio", -4f, -8f, 0f, 16f);
            CityKit.Fill(env, "Muro_Inicio_Visual", -8f, -8f, -0.4f, 16f, new Color32(40, 27, 29, 255), CityKit.LayerProps, 5);
            CityKit.Piece(env, "S3_PG_24", -1.8f, 0f, CityKit.LayerProps, 6, false, new Color(0.7f, 0.58f, 0.58f));
            CityKit.Piece(env, "S3_PG_23", -4.6f, 4.4f, CityKit.LayerProps, 6, true, new Color(0.6f, 0.5f, 0.5f));
            CityKit.Piece(env, "S2_PG_66", -0.9f, 0f, CityKit.LayerProps, 4);
            var shaft = BunkerLayers.Load("Ascensor", "MG_Hueco_Estructura");
            if (shaft != null)
            {
                var sr = CityKit.Piece(env, "S2_PG_66", 3.5f, 0f, CityKit.LayerNear, 2, false, null, "Hueco_Ascensor");
                sr.sprite = shaft;
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = new Vector2(shaft.bounds.size.x, 9f);
                sr.color = new Color(0.8f, 0.68f, 0.66f);
            }
            var cabin = BunkerLayers.Load("Ascensor", "PG_Ascensor_Plataforma");
            if (cabin != null)
            {
                var sr = CityKit.Piece(env, "S2_PG_66", 3.5f, -0.35f, CityKit.LayerGround, 1, false, null, "Plataforma_Ascensor");
                sr.sprite = cabin;
            }

            // Suelo con dos huecos poco profundos (se sale saltando).
            CityKit.Ground(env, "Suelo_A", 0f, 34f, 0f, 8f, 0);
            CityKit.Ground(env, "Hueco1_Fondo", 34f, 37f, -1.6f, 6.4f, 2);
            CityKit.Ground(env, "Suelo_B", 37f, 46f, 0f, 8f, 1);
            CityKit.Ground(env, "Hueco2_Fondo", 46f, 49f, -2f, 6f, 3);
            CityKit.Ground(env, "Suelo_C", 49f, 80f, 0f, 8f, 4);

            // Tramo 2: vehículos abandonados y escombros.
            CityKit.Obstacle(obs, "S1_FG_01", 12f, 0f, new Vector2(3.5f, 1.05f));
            CityKit.Obstacle(obs, "S1_FG_05", 16.5f, 0f, new Vector2(2.2f, 0.55f), CityKit.LayerProps, 2);
            CityKit.Obstacle(obs, "S1_PG_19", 21f, 0f, new Vector2(1.15f, 0.95f));
            CityKit.Obstacle(obs, "S1_FG_02", 26.5f, 0f, new Vector2(4f, 1.15f));
            CityKit.Obstacle(obs, "S1_PG_29", 31f, 0f, new Vector2(1.4f, 0.9f));

            // Tramo 3: derrumbes, huecos y plataformas improvisadas.
            CityKit.Piece(obs, "S1_FG_32", 35.5f, -1.6f, CityKit.LayerProps, 1);
            CityKit.Obstacle(obs, "S1_PG_06", 41f, 0f, new Vector2(2.8f, 1.35f));
            CityKit.Piece(obs, "S1_PG_31", 47.5f, -2f, CityKit.LayerProps, 1);
            CityKit.Obstacle(obs, "S1_PG_23", 51.5f, 0f, new Vector2(1.7f, 1f));
            CityKit.Platform(plat, "S1_PG_11", 56f, 2.4f);

            // Tramo 4: plataforma elevada (y = 3,4; un salto normal llega a 2,5). Solo se alcanza con el apoyo del compañero.
            const float ledgeX0 = 64f, ledgeX1 = 75f, ledgeTop = 3.4f;
            CityKit.Solid(plat, "Plataforma_Elevada", ledgeX0, ledgeTop - 0.7f, ledgeX1, ledgeTop);
            CityKit.PieceTop(plat, "S1_PG_37", 65.8f, ledgeTop, CityKit.LayerProps, 1);
            CityKit.PieceTop(plat, "S1_PG_39", 69.3f, ledgeTop, CityKit.LayerProps, 1);
            CityKit.PieceTop(plat, "S1_PG_38", 73.3f, ledgeTop, CityKit.LayerProps, 1, true);
            CityKit.Piece(plat, "S3_PG_11", 66.3f, 0f, CityKit.LayerProps, -2);
            CityKit.Piece(plat, "S3_PG_11", 73.4f, 0f, CityKit.LayerProps, -2);
            // El que ayuda se coloca justo al pie del borde (sin quedar debajo): el compañero salta en vertical.
            BoostPoint(c, inter, ledgeX0 - 0.85f);
            // Ruta individual: por debajo de la plataforma y sobre un muro de escombros con un escalón.
            CityKit.Obstacle(obs, "S1_FG_06", 68f, 0f, new Vector2(2.4f, 0.6f));
            CityKit.Obstacle(obs, "S1_PG_24", 76.8f, 0f, new Vector2(1f, 1.05f));
            CityKit.Obstacle(obs, "S1_PG_42", 78.4f, 0f, new Vector2(1.5f, 2.2f));

            // Ambientación: farolas, señales, árboles secos, vehículos al fondo y hogueras.
            CityKit.Piece(env, "S1_FG_16", 8f, 0f, CityKit.LayerNear, 3);
            CityKit.Piece(env, "S1_FG_21", 18f, 0f, CityKit.LayerNear, 3);
            CityKit.Piece(env, "S1_FG_12", 24f, 0f, CityKit.LayerNear, 1);
            CityKit.Piece(env, "S1_FG_09", 29.3f, 0f, CityKit.LayerProps, -3);
            CityKit.Piece(env, "S1_FG_17", 33f, 0f, CityKit.LayerNear, 3);
            CityKit.Piece(env, "S1_FG_23", 44f, 0f, CityKit.LayerNear, 2);
            CityKit.Piece(env, "S1_FG_10", 52.6f, 0f, CityKit.LayerProps, -3);
            CityKit.Piece(env, "S1_FG_03", 58.5f, 0f, CityKit.LayerNear, 0, false, new Color(0.7f, 0.6f, 0.6f));
            CityKit.Piece(env, "S1_FG_15", 38.5f, 0f, CityKit.LayerNear, 1);
            CityKit.Piece(env, "S1_FG_25", 6.5f, -0.2f, CityKit.LayerFront, 0, false, new Color(0.55f, 0.42f, 0.4f));
            CityKit.Piece(env, "S1_FG_31", 14.5f, -0.5f, CityKit.LayerFront, 0, false, new Color(0.55f, 0.42f, 0.4f));
            CityKit.Piece(env, "S1_FG_26", 39.5f, -0.4f, CityKit.LayerFront, 0, false, new Color(0.55f, 0.42f, 0.4f));
            CityKit.Piece(env, "S1_FG_07", 62f, -0.6f, CityKit.LayerFront, 0, false, new Color(0.5f, 0.38f, 0.36f));
            BurningBarrel(env, 9.6f, 0f);
            BurningBarrel(env, 53.8f, 0f);
            Glow(env, 8.6f, 3.4f, LampLight, 3.5f, 0.5f, true);
        }

        /// <summary>Ayudar al compañero a subir: puesto al pie de la plataforma y el apoyo que aparece sobre el que ayuda.</summary>
        static void BoostPoint(Ctx c, Transform parent, float x)
        {
            var station = Station(parent, "Apoyo_Companero", x, 0f, 1.2f, 2f);
            var support = new GameObject("Apoyo") { layer = Layer.Ground };
            support.transform.SetParent(station.transform, false);
            var box = support.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.9f, 0.2f);
            box.usedByEffector = true;
            var eff = support.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true;
            eff.surfaceArc = 160f;
            station.gameObject.AddComponent<BoostSupport>().Configure(c.Mechanisms, box);
        }

        /// <summary>
        /// Sector 2 — Calles abandonadas. Tres Slim separados, un Bat colgado en las alturas, plataformas sobre un socavón
        /// y el automóvil que bloquea la calle bajo un edificio derrumbado: empujándolo los dos cae al socavón y deja el
        /// paso libre; la ruta individual va por encima del edificio derrumbado. Termina con la panorámica de la avenida.
        /// </summary>
        static void Sector2(Ctx c, Transform s)
        {
            var env = Sub(s, "Environment");
            var plat = Sub(s, "Platforms");
            var obs = Sub(s, "Obstacles");
            var enemies = Sub(s, "Enemies");
            var inter = Sub(s, "Interactions");
            var cine = Sub(s, "Cinematics");

            CityKit.Ground(env, "Suelo_A", 80f, 116f, 0f, 8f, 1);
            CityKit.Ground(env, "Bache_Fondo", 116f, 119f, -1.5f, 6.5f, 2);
            CityKit.Ground(env, "Suelo_B", 119f, 145f, 0f, 8f, 3);
            CityKit.Ground(env, "Socavon1_Fondo", 145f, 151f, -2.2f, 5.8f, 0);
            CityKit.Ground(env, "Suelo_C", 151f, 166f, 0f, 8f, 4);
            CityKit.Ground(env, "Socavon2_Fondo", 166f, 170f, -1.4f, 6.6f, 1);
            CityKit.Ground(env, "Suelo_D", 170f, 182f, 0f, 8f, 2);

            // Tramo 2: tres Slim separados. Tramo 3: un Bat colgado bajo un balcón.
            Encounter(enemies, "S2_Encuentro_Slim1", 90f, Slime(c, enemies, 97f));
            Encounter(enemies, "S2_Encuentro_Slim2", 106f, Slime(c, enemies, 113f));
            Encounter(enemies, "S2_Encuentro_Slim3", 121f, Slime(c, enemies, 128.5f));
            CityKit.PieceTop(env, "S2_PG_21", 139.5f, 6.2f, CityKit.LayerProps, -1);
            Encounter(enemies, "S2_Encuentro_Bat", 130f, Bat(c, enemies, 139.5f, 4.35f));

            // Obstáculos de la calle.
            CityKit.Obstacle(obs, "S2_PG_39", 101.5f, 0f, new Vector2(3.8f, 1.25f));
            CityKit.Piece(obs, "S2_PG_49", 93f, 0f, CityKit.LayerProps, 2);
            CityKit.Obstacle(obs, "S2_PG_37", 110f, 0f, new Vector2(1.9f, 0.95f));
            CityKit.Piece(obs, "S1_FG_32", 117.5f, -1.5f, CityKit.LayerProps, 1);
            CityKit.Obstacle(obs, "S2_PG_46", 124f, 0f, new Vector2(1.8f, 0.9f));

            // Tramo 4: plataformas sobre el socavón y hacia el edificio derrumbado.
            CityKit.Obstacle(obs, "S2_PG_52", 141.2f, 0f, new Vector2(0.75f, 0.9f));
            CityKit.Obstacle(obs, "S2_PG_73", 143.3f, 0f, new Vector2(1.9f, 1.35f));
            CityKit.Platform(plat, "S2_PG_19", 148f, 1.6f);
            CityKit.Obstacle(obs, "S2_PG_77", 149.8f, -2.2f, new Vector2(1f, 0.6f));
            CityKit.Platform(plat, "S2_PG_20", 153.2f, 2.4f);

            // Tramo 5: el edificio derrumbado hace de techo bajo (2,2 u) y el automóvil tapa el paso.
            const float roofX0 = 156f, roofX1 = 171f, roofBottom = 2.2f, roofTop = 3.6f;
            CityKit.Solid(plat, "Edificio_Derrumbado", roofX0, roofBottom, roofX1, roofTop);
            CityKit.Fill(plat, "Edificio_Derrumbado_Interior", roofX0, roofBottom, roofX1, roofTop, CityKit.InteriorWall, CityKit.LayerProps, -1);
            CityKit.SlabRow(plat, "Losas_Techo_Bajo", roofX0, roofX1, roofTop, new[] { "S2_PG_81", "S2_PG_83", "S2_PG_73" }, 0);
            foreach (var (piece, x) in new[] { ("S2_PG_36", 157.4f), ("S2_PG_38", 160.6f), ("S2_PG_36", 163.8f), ("S2_PG_30", 167.3f), ("S2_PG_36", 170f) })
                CityKit.Piece(plat, piece, x, roofTop - 0.25f, CityKit.LayerProps, 2);
            CityKit.Piece(plat, "S2_PG_35", 155.2f, 0f, CityKit.LayerNear, 4);
            CityKit.Piece(plat, "S3_PG_45", 163.5f, roofBottom - 0.6f, CityKit.LayerProps, 3, true);
            Car(c, inter, 163.5f, 166f, 170f);

            // Tramo 6: exploración final.
            CityKit.Obstacle(obs, "S2_PG_36", 174.5f, 0f, new Vector2(2.4f, 0.6f));
            BurningBarrel(env, 177.2f, 0f);
            CityKit.Piece(obs, "S2_PG_54", 180f, 0f, CityKit.LayerProps, 2);

            // Ambientación.
            foreach (var x in new[] { 85f, 119.5f, 150.5f })
            {
                CityKit.Piece(env, "S2_PG_42", x, 0f, CityKit.LayerNear, 4);
                Glow(env, x + 0.4f, 3.3f, LampLight, 3.2f, 0.45f, true);
            }
            CityKit.Piece(env, "S2_PG_44", 133f, 0f, CityKit.LayerNear, 3);
            CityKit.Piece(env, "S1_FG_20", 104f, 0f, CityKit.LayerNear, 4);
            CityKit.Piece(env, "S2_PG_40", 88f, 0f, CityKit.LayerProps, -2);
            CityKit.Piece(env, "S2_PG_55", 99.5f, 0f, CityKit.LayerProps, 3);
            CityKit.Piece(env, "S2_PG_31", 115f, 0f, CityKit.LayerNear, 2);
            CityKit.Piece(env, "S1_FG_28", 96f, -0.5f, CityKit.LayerFront, 0, false, new Color(0.5f, 0.4f, 0.38f));
            CityKit.Piece(env, "S1_FG_29", 136f, -0.4f, CityKit.LayerFront, 0, false, new Color(0.5f, 0.4f, 0.38f));
            BurningBarrel(env, 126.5f, 0f);

            // Tramo 7: salida a una avenida amplia y panorámica de la ciudad.
            Sequence(c, cine, "Panoramica_Avenida", 176f, 182f, -2f, 10f, true, new[]
            {
                Shot(199f, 8.5f, 8f, 2.6f, 2.4f),
                Shot(186f, 4.2f, Level2Builder.OrthoSize, 1.8f, 0.2f),
            }, "DISTRITO DESTRUIDO");
        }

        /// <summary>Automóvil cooperativo: empujado por los dos avanza y cae al socavón, quedando a ras de la calle.</summary>
        static void Car(Ctx c, Transform parent, float x, float pitX0, float pitX1)
        {
            var root = new GameObject("Automovil_Cooperativo");
            root.transform.SetParent(parent, false);
            var car = CityKit.Obstacle(root.transform, "S2_PG_39", x, 0f, new Vector2(3.8f, 1.3f), CityKit.LayerProps, 4, false, "Automovil");
            var body = car.gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var motion = car.gameObject.AddComponent<DrivenMotion>();
            var pitCenter = (pitX0 + pitX1) * 0.5f;
            motion.Configure(new[] { Vector2.zero, new Vector2(pitCenter - x, 0f), new Vector2(pitCenter - x, -1.3f) }, 0f, 0f);
            // Los dos empujan desde detrás (a la izquierda) del automóvil.
            var station = Station(car.transform, "Empujar_Automovil", x - 3.2f, 0f, 2.8f, 1.9f);
            var mech = root.AddComponent<CoopDriveMechanism>();
            mech.Configure(new List<Interactable> { station }, motion, c.Mechanisms.carPushDuration, true);
            Builders.CoopBuilder.ProgressBar(root.transform, mech, new Vector3(x - 1.5f, 1.85f, 0f), 2f);
        }
    }
}
