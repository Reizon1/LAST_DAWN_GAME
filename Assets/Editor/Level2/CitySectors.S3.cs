using System.Collections.Generic;
using LastDawn.Hazards;
using LastDawn.Interaction;
using UnityEngine;
using Ctx = LastDawn.EditorTools.Level2.Level2Builder.Context;

namespace LastDawn.EditorTools.Level2
{
    public static partial class CitySectors
    {
        // Edificio derrumbado del sector 3.
        const float BuildingX0 = 256f, BuildingX1 = 312f, CorridorCeiling = 3.2f, ShaftX0 = 282f, ShaftX1 = 300f, RoofY = 14f;
        const float BeamX = 268f;

        /// <summary>
        /// Sector 3 — Distrito destruido. Un Slim entre vehículos, dos Slim (uno de frente y otro saliendo de entre los
        /// escombros), un Bat sobre un edificio derrumbado; zona de plataformas con derrumbe por proximidad (sin daño)
        /// y plataformas que ceden con el peso; el edificio: pasillo con la viga (cooperativa, paso rápido o sótano entre
        /// escombros), ascenso vertical sin enemigos, salida por el techo con la panorámica de la autopista, descenso por
        /// la rampa rota y el pasaje final hasta el acceso a la autopista.
        /// </summary>
        static void Sector3(Ctx c, Transform s)
        {
            var env = Sub(s, "Environment");
            var plat = Sub(s, "Platforms");
            var obs = Sub(s, "Obstacles");
            var enemies = Sub(s, "Enemies");
            var hazards = Sub(s, "Collapse Systems");
            var inter = Sub(s, "Interactions");
            var cine = Sub(s, "Cinematics");

            // Calle del distrito y zona de derrumbes.
            CityKit.Ground(env, "Suelo_Distrito", 182f, 246f, 0f, 8f, 2);
            CityKit.Ground(env, "Socavon_Fondo", 246f, 256f, -3f, 5f, 4);
            CityKit.Ground(env, "Suelo_Entrada_Edificio", 256f, 262f, 0f, 8f, 1);

            // Tramo 2: un Slim caminando entre vehículos y escombros.
            CityKit.Obstacle(obs, "S1_FG_01", 194.5f, 0f, new Vector2(3.5f, 1.05f));
            CityKit.Obstacle(obs, "S2_PG_39", 203.5f, 0f, new Vector2(3.8f, 1.25f), CityKit.LayerProps, 2, true);
            Encounter(enemies, "S3_Encuentro_Slim1", 189f, Slime(c, enemies, 198.8f));
            // Tramo 3: dos Slim, uno de frente y otro escondido entre los escombros (montón en primer plano).
            CityKit.Piece(obs, "S3_PG_46", 211.5f, -0.1f, CityKit.LayerFront, 1, false, new Color(0.62f, 0.5f, 0.48f), "Escombros_Ocultan_Slim");
            Encounter(enemies, "S3_Encuentro_Slim2y3", 206.5f, Slime(c, enemies, 216.8f, 0f, "Slime_Frente"), Slime(c, enemies, 211.5f, 0f, "Slime_Lateral"));
            // Tramo 4: Bat sobre un edificio parcialmente derrumbado.
            CityKit.Piece(env, "S3_PG_19", 228.5f, 0f, CityKit.LayerNear, 3);
            CityKit.PieceTop(env, "S3_PG_30", 227f, 6.3f, CityKit.LayerProps, -1);
            Encounter(enemies, "S3_Encuentro_Bat", 219f, Bat(c, enemies, 227f, 4.7f));

            // Tramo 5A: columna que se derrumba al acercarse y queda tumbada como un escalón (sin daño).
            ProximityColumn(c, hazards, 237.2f);
            // Tramo 5B: plataformas debilitadas sobre el socavón (se sale por los escalones de escombros).
            WeightPlatform(c, hazards, "Plataforma_Debil_1", 247.8f, 0.5f, 2.2f);
            CityKit.Platform(plat, "S3_PG_33", 250.6f, 1.0f, 1.9f, false);
            WeightPlatform(c, hazards, "Plataforma_Debil_2", 253.3f, 0.7f, 1.6f);
            // Escalones para salir del socavón (sin nada encima que estorbe el salto).
            CityKit.Obstacle(obs, "S3_PG_57", 254.9f, -3f, new Vector2(0.9f, 1.2f));
            CityKit.Obstacle(obs, "S3_PG_60", 255.55f, -3f, new Vector2(0.9f, 2.4f));

            Building(c, s, env, plat, obs, hazards, inter, cine);
            FinalAccess(env, obs);

            // Ambientación del distrito.
            CityKit.Piece(env, "S3_PG_19", 186f, 0f, CityKit.LayerNear, 2, true, new Color(0.85f, 0.72f, 0.7f));
            CityKit.Piece(env, "S3_PG_23", 191f, 0f, CityKit.LayerNear, 4);
            CityKit.Piece(env, "S3_PG_44", 214f, 0f, CityKit.LayerNear, 2);
            CityKit.Piece(env, "S3_PG_42", 221.5f, 0f, CityKit.LayerProps, -2);
            CityKit.Piece(env, "S3_PG_18", 242.3f, 0f, CityKit.LayerNear, 3);
            CityKit.Piece(env, "S3_PG_41", 184.5f, 0f, CityKit.LayerProps, 2);
            CityKit.Piece(env, "S3_PG_47", 208f, 0f, CityKit.LayerProps, -1);
            CityKit.Piece(env, "S1_FG_04", 232f, -0.5f, CityKit.LayerFront, 0, false, new Color(0.5f, 0.4f, 0.38f));
            BurningBarrel(env, 205.6f, 0f);
            BurningBarrel(env, 244.5f, 0f);
        }

        static void ProximityColumn(Ctx c, Transform parent, float x)
        {
            var root = new GameObject("Columna_Derrumbe_Proximidad");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(x, 0f, 0f);
            var column = CityKit.Piece(root.transform, "S3_PG_25", x, 0f, CityKit.LayerProps, 3, false, null, "Columna");
            column.gameObject.layer = Layer.Ground;
            var box = column.gameObject.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.1f, 4.4f);
            box.offset = new Vector2(0f, 2.2f);
            var body = column.gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            // Cae hacia delante (lejos de quien se acerca) girando sobre su base: queda tumbada, 1,1 u de alto.
            var motion = column.gameObject.AddComponent<DrivenMotion>();
            motion.Configure(new[] { Vector2.zero, new Vector2(0.55f, 0f) }, 0f, -90f);
            var warning = Warning(c, root.transform, column.transform, new Vector2(x, 2.6f), new Vector2(1.1f, 3.2f), 1.2f, 4.6f);
            var collapse = root.AddComponent<ProximityCollapse>();
            collapse.Configure(c.Hazards, motion, box, warning);
        }

        static WeightCollapsePlatform WeightPlatform(Ctx c, Transform parent, string name, float x, float top, float width)
        {
            var go = new GameObject(name) { layer = Layer.Ground };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, top - 0.2f, 0f);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(width, 0.4f);
            // De un solo sentido, como las demás plataformas: no corta los saltos desde abajo.
            box.usedByEffector = true;
            var effector = go.AddComponent<PlatformEffector2D>();
            effector.useOneWay = true;
            effector.surfaceArc = 160f;
            var visual = CityKit.PieceTop(go.transform, width > 2.2f ? "S3_PG_31" : "S3_PG_35", x, top + 0.05f, CityKit.LayerProps, 2);
            visual.name = "Visual";
            var warning = Warning(c, go.transform, visual.transform, new Vector2(x, top - 0.35f), new Vector2(width, 0.8f), width, 0f);
            var platform = go.AddComponent<WeightCollapsePlatform>();
            platform.Configure(c.Hazards, visual.transform, warning);
            return platform;
        }

        static void Building(Ctx c, Transform s, Transform env, Transform plat, Transform obs, Transform hazards, Transform inter, Transform cine)
        {
            var b = Sub(s, "Edificio_Derrumbado");
            // Interior (fondo) y fachada.
            CityKit.Fill(b, "Interior", BuildingX0, 0f, BuildingX1, RoofY, CityKit.InteriorWall, CityKit.LayerNear, 6);
            // Fondo del interior: paredes con ventanas y puertas en cada piso y forjados rotos detrás.
            var wallTint = new Color(0.46f, 0.37f, 0.39f);
            string[] walls = { "S3_PG_49", "S3_PG_48", "S3_PG_26", "S3_PG_59", "S3_PG_50", "S3_PG_24" };
            CityKit.WallRow(b, "Pared_Planta_Baja", BuildingX0 + 1.2f, BuildingX1, 0f, walls, wallTint, CityKit.LayerNear, 7, 1.4f);
            CityKit.WallRow(b, "Pared_Piso_1", BuildingX0 + 1.2f, BuildingX1, 4.7f, new[] { "S3_PG_26", "S3_PG_49", "S3_PG_23", "S3_PG_59" }, wallTint, CityKit.LayerNear, 7, 1.1f);
            CityKit.WallRow(b, "Pared_Piso_2", BuildingX0 + 1.2f, BuildingX1, 9.3f, new[] { "S3_PG_24", "S3_PG_50", "S3_PG_27", "S3_PG_49" }, wallTint, CityKit.LayerNear, 7, 1.3f);
            CityKit.WallRow(b, "Forjado_Roto_1", ShaftX0 + 0.5f, ShaftX1, 4.5f, new[] { "S3_PG_30", "S3_PG_36", "S3_PG_31" }, new Color(0.4f, 0.32f, 0.34f), CityKit.LayerNear, 8, 2.6f);
            CityKit.WallRow(b, "Forjado_Roto_2", ShaftX0 + 2f, ShaftX1, 9.1f, new[] { "S3_PG_32", "S3_PG_30" }, new Color(0.4f, 0.32f, 0.34f), CityKit.LayerNear, 8, 3.4f);
            CityKit.Piece(b, "S3_PG_44", 262f, CorridorCeiling + 0.6f, CityKit.LayerNear, 7, false, new Color(0.7f, 0.6f, 0.6f));
            CityKit.Solid(b, "Fachada_Sobre_Entrada", BuildingX0, CorridorCeiling, BuildingX0 + 1f, RoofY);
            CityKit.Piece(b, "S3_PG_23", BuildingX0 + 0.3f, CorridorCeiling, CityKit.LayerProps, 4);

            // Pasillo horizontal (techo a 3,2 u) con el sótano entre escombros como ruta alternativa.
            CityKit.Solid(b, "Techo_Pasillo", BuildingX0, CorridorCeiling, ShaftX0, CorridorCeiling + 0.8f);
            for (var x = BuildingX0 + 1f; x < ShaftX0; x += 2.2f)
                CityKit.PieceTop(b, x % 4.4f < 2.2f ? "S3_PG_37" : "S3_PG_38", x + 1.1f, CorridorCeiling + 0.8f, CityKit.LayerProps, 1);
            Slab(b, "Suelo_Pasillo_1", 264f, 271.5f);
            CityKit.Ground(b, "Suelo_Pasillo_2", 274f, ShaftX1, 0f, 8f, 3);
            CityKit.Solid(b, "Suelo_Sotano", 260f, -10f, 276f, -2.6f);
            CityKit.Fill(b, "Sotano", 262f, -2.6f, 274f, -0.5f, new Color32(30, 20, 22, 255), CityKit.LayerGround, -4);
            CityKit.Obstacle(obs, "S3_PG_57", 262.9f, -2.6f, new Vector2(0.9f, 1.2f));
            CityKit.Obstacle(obs, "S3_PG_57", 273.1f, -2.6f, new Vector2(0.9f, 1.2f));
            // Hueco de salida del sótano: 2,5 u para trepar al escalón sin tocar la losa con la cabeza.
            CityKit.Piece(obs, "S3_PG_41", 268f, -2.6f, CityKit.LayerProps, 1);
            CityKit.Piece(b, "S3_PG_43", 259.5f, 0f, CityKit.LayerProps, -3);
            CityKit.Piece(b, "S3_PG_43", 278f, 0f, CityKit.LayerProps, -3);
            Glow(b, 270f, 2.4f, new Color(1f, 0.65f, 0.4f), 4f, 0.5f);
            Beam(c, b);

            // Ascenso vertical (sin enemigos): plataformas estables e inestables entre los pisos derrumbados.
            CityKit.Solid(b, "Muro_Izquierdo_Hueco", ShaftX0 - 1f, CorridorCeiling + 0.8f, ShaftX0, RoofY);
            CityKit.Solid(b, "Bloque_Derecho", ShaftX1, 0f, BuildingX1, RoofY - 0.6f);
            CityKit.Fill(b, "Bloque_Derecho_Visual", ShaftX1, 0f, BuildingX1, RoofY - 0.6f, new Color32(40, 28, 30, 255), CityKit.LayerProps, -6);
            CityKit.Platform(plat, "S3_PG_32", 285f, 2f, 2.6f);
            WeightPlatform(c, hazards, "Plataforma_Debil_Ascenso_1", 289.2f, 3.8f, 2.4f);
            CityKit.Platform(plat, "S3_PG_31", 293.6f, 5.4f, 2.6f);
            // Separación horizontal entre bordes de 1 a 1,9 u y desnivel de 1,6 a 1,8 u: saltos sin carrerilla.
            CityKit.Platform(plat, "S3_PG_37", 297.2f, 7f, 2.6f);
            WeightPlatform(c, hazards, "Plataforma_Debil_Ascenso_2", 293.4f, 8.8f, 2.4f);
            CityKit.Platform(plat, "S3_PG_32", 289.6f, 10.6f, 2.6f);
            CityKit.Platform(plat, "S3_PG_38", 292.9f, 12.4f, 2.4f);
            foreach (var (piece, x, y) in new[] { ("S3_PG_03", 284.5f, 4.2f), ("S3_PG_05", 296.5f, 9.6f), ("S3_PG_13", 286f, 12.2f) })
                CityKit.Piece(b, piece, x, y, CityKit.LayerProps, -4, false, new Color(0.65f, 0.55f, 0.55f));
            Glow(b, 293f, 13.5f, new Color(1f, 0.7f, 0.45f), 6f, 0.7f);

            // Techo: hueco sobre las dos últimas plataformas (los saltos no chocan con él) y la azotea hacia la derecha.
            CityKit.Solid(b, "Techo_Izquierdo", BuildingX0, RoofY - 0.6f, 288.5f, RoofY);
            CityKit.Solid(b, "Azotea", 296f, RoofY - 0.6f, BuildingX1, RoofY);
            for (var x = BuildingX0; x < BuildingX1 - 1f; x += 3f)
                if (x < 286f || x > 295f) CityKit.PieceTop(b, "S3_PG_30", x + 1.5f, RoofY + 0.1f, CityKit.LayerProps, 1);
            CityKit.Piece(b, "S3_PG_28", 309f, RoofY, CityKit.LayerProps, -1);

            // Salida cinematográfica por el techo: la cámara se aleja y revela la autopista destruida.
            Sequence(c, cine, "Panoramica_Autopista_Techo", 300f, 307f, RoofY - 1f, RoofY + 4f, true, new[]
            {
                Shot(303.5f, RoofY + 2.2f, Level2Builder.OrthoSize, 0.8f, 0.8f),
                Shot(326f, RoofY + 1f, 8.5f, 3f, 2.6f),
                Shot(310f, RoofY + 1.2f, Level2Builder.OrthoSize, 2f, 0.2f),
            }, "LA AUTOPISTA");

            // Descenso por la rampa parcialmente destruida (tramos inclinados con huecos y pequeños saltos).
            var tops = new[] { 12.4f, 10.8f, 9.2f, 7.6f, 6.0f, 4.4f, 2.8f };
            for (var i = 0; i < tops.Length; i++)
            {
                var x0 = BuildingX1 + i * 4f + (i == 0 ? 0f : 0.4f);
                var x1 = BuildingX1 + i * 4f + 3.6f;
                CityKit.Solid(plat, $"Rampa_Tramo_{i + 1}", x0, tops[i] - 0.5f, x1, tops[i]);
                CityKit.PieceTop(plat, i % 2 == 0 ? "S3_PG_14" : "S3_PG_16", (x0 + x1) * 0.5f, tops[i] + 0.15f, CityKit.LayerProps, 1, true);
            }
            CityKit.Ground(env, "Calle_Bajo_Rampa", BuildingX1, CityLayout.Sectors[2].XEnd, 0f, 8f, 1);
            for (var x = BuildingX1 + 2f; x < 340f; x += 8f)
                CityKit.Piece(env, "S3_PG_21", x, 0f, CityKit.LayerProps, -3, false, new Color(0.7f, 0.6f, 0.6f));
        }

        /// <summary>Losa del pasillo: deja debajo el sótano (2,1 u de alto) por el que se rodea la viga.</summary>
        static void Slab(Transform parent, string name, float x0, float x1)
        {
            CityKit.Solid(parent, name, x0, -0.5f, x1, 0f);
            for (var x = x0; x < x1 - 0.1f; x += 2.5f)
                CityKit.PieceTop(parent, "S3_PG_31", x + 1.25f, 0.05f, CityKit.LayerGround, 1);
        }

        /// <summary>Viga que bloquea el pasillo, con un puesto a cada lado (para poder intercambiarse).</summary>
        static void Beam(Ctx c, Transform parent)
        {
            var root = new GameObject("Viga_Cooperativa");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(BeamX, 0f, 0f);
            var beam = new GameObject("Viga") { layer = Layer.Ground };
            beam.transform.SetParent(root.transform, false);
            beam.transform.position = new Vector3(BeamX, 0.6f, 0f);
            var box = beam.AddComponent<BoxCollider2D>();
            box.size = new Vector2(3f, 1.3f);
            box.offset = new Vector2(0f, 0.65f);
            beam.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            var visual = CityKit.Piece(beam.transform, "S1_PG_14", BeamX, 0.6f, CityKit.LayerProps, 5, false, new Color(0.9f, 0.8f, 0.78f), "Visual");
            visual.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            // Cadenas que la sujetan al techo (se esconden detrás del techo al subir).
            var chain = BunkerLayers.Load("Ascensor", "PG_Cadena_Vertical");
            if (chain != null)
                foreach (var dx in new[] { -1.1f, 1.1f })
                {
                    var link = new GameObject("Cadena");
                    link.transform.SetParent(visual.transform, false);
                    link.transform.localPosition = new Vector3(dx, 2.6f, 0f);
                    var sr = link.AddComponent<SpriteRenderer>();
                    sr.sprite = chain;
                    sr.drawMode = SpriteDrawMode.Tiled;
                    sr.size = new Vector2(chain.bounds.size.x, 3f);
                    sr.sortingLayerName = CityKit.LayerProps;
                    sr.sortingOrder = 0;
                }
            var warning = Warning(c, root.transform, visual.transform, new Vector2(BeamX, 1.25f), new Vector2(3f, 1f), 3f, 2.4f);
            var left = Station(root.transform, "Viga_Puesto_Izquierdo", BeamX - 3.2f, 0f, 1.4f, 2f);
            var right = Station(root.transform, "Viga_Puesto_Derecho", BeamX + 3.2f, 0f, 1.4f, 2f);
            var gate = root.AddComponent<BeamGate>();
            gate.Configure(c.Mechanisms, new List<Interactable> { left, right }, beam.transform, box, 1.4f, warning);
            Builders.CoopBuilder.ProgressBar(root.transform, gate, new Vector3(BeamX, CorridorCeiling - 0.35f, 0f), 2.4f);
        }

        /// <summary>Acceso final: pasaje bajo una pequeña construcción derrumbada, entre paredes y bloques de concreto.</summary>
        static void FinalAccess(Transform env, Transform obs)
        {
            const float x0 = 343f, x1 = 353f, ceiling = 2.9f;
            CityKit.Solid(env, "Construccion_Derrumbada", x0, ceiling, x1, ceiling + 1.6f);
            CityKit.Fill(env, "Construccion_Derrumbada_Visual", x0, ceiling, x1, ceiling + 1.6f, new Color32(48, 33, 34, 255), CityKit.LayerProps, -1);
            CityKit.SlabRow(env, "Losas_Construccion", x0, x1, ceiling + 1.6f, new[] { "S3_PG_40", "S3_PG_31", "S3_PG_33" }, 0);
            CityKit.Piece(env, "S3_PG_42", 348f, ceiling + 0.8f, CityKit.LayerProps, 2);
            CityKit.Piece(env, "S3_PG_62", 345.5f, ceiling + 1.2f, CityKit.LayerProps, 3);
            CityKit.Piece(env, "S3_PG_52", x0 - 0.4f, 0f, CityKit.LayerProps, 3);
            CityKit.Piece(env, "S3_PG_52", x1 + 0.4f, 0f, CityKit.LayerProps, 3, true);
            CityKit.Obstacle(obs, "S3_PG_41", 346.2f, 0f, new Vector2(1.9f, 0.6f));
            CityKit.Obstacle(obs, "S3_PG_57", 349.8f, 0f, new Vector2(0.8f, 0.85f));
            CityKit.Obstacle(obs, "S3_PG_69", 352f, 0f, new Vector2(1.2f, 0.6f));
        }
    }
}
