using LastDawn.Config;
using LastDawn.Environment;
using LastDawn.Interaction;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>
    /// Puzle del contrapeso de la puerta blindada (sección 6, planta superior), sustituye al de mantener dos botones:
    ///   placa de presión (Eva) · palanca (Alex) · polea, cadena y contrapeso · puerta blindada con tres estados ·
    ///   luces indicadoras · barra de progreso · límite invisible al otro lado de la puerta.
    /// Arte en Assets/Art/Nivel1_Bunker/Capas/Ascensor (PPU y pivotes en BunkerLayers.ElevatorPieces).
    /// Todo se genera aquí: no editar la escena a mano.
    /// </summary>
    public static class Section6PuzzleBuilder
    {
        public static CounterweightPuzzleConfig Config() => ProjectSetup.EnsureAsset<CounterweightPuzzleConfig>("CounterweightPuzzleConfig");

        static readonly Color Amber = new Color(1f, 0.6f, 0.2f);
        static readonly Color Red = new Color(1f, 0.22f, 0.18f);

        // Medidas del arte (en u) que fijan dónde se enganchan las piezas entre sí.
        const float PlateSink = 0.25f;        // la base de la placa queda bajo el suelo (tras el Tilemap)
        const float ChainOffsetX = 0.545f;    // la cadena sale del lado derecho de la rueda de la polea
        const float ChainAxleDepth = 0.63f;   // eje de la polea bajo su borde superior
        const float WeightRestHeight = 3.2f;  // parte de arriba del contrapeso en reposo, sobre el suelo

        public static CounterweightPuzzle Build(Transform s6Root, GameObject doorObject)
        {
            var s6 = LevelLayout.Sectors[5];
            var floorY = SectionBuilders.S6UpperFloorY;
            var ceilingY = floorY + SectionBuilders.S6UpperHeight;
            var doorLeft = s6.XStart + SectionBuilders.S6DoorX;
            var doorRight = doorLeft + SectionBuilders.S6DoorWidth;

            var root = Blockout.Group(s6Root, "PuzleContrapeso_S6");
            var lights = Blockout.Group(root, "LucesIndicadoras");

            // ---- Placa de presión (Eva). Se dibuja tras el suelo: solo asoma la parte de arriba.
            var plateX = s6.XStart + SectionBuilders.S6PlateX;
            var plate = new GameObject("PlacaPresion_S6").transform;
            plate.SetParent(root, false);
            plate.position = new Vector3(plateX, floorY, 0f);
            var plateArt = Art(plate, "Arte", "LD_Placa_Presion_V2", new Vector3(0f, -PlateSink, 0f), "Default", -1, true);
            var plateLight = Indicator(lights, "LuzPlaca", new Vector3(plateX, floorY + 0.55f, 0f), Amber, 0.9f, 1.3f);

            // ---- Palanca (Alex): interactuable con el aviso de siempre; el rectángulo del blockout se oculta.
            var leverX = s6.XStart + SectionBuilders.S6PuzzleLeverX;
            var lever = SectionBuilders.MakeInteractable(root, "PalancaContrapeso_S6", leverX - 0.5f, 1f, 1.5f,
                new Color32(90, 160, 80, 255), InteractorFilter.AlexOnly);
            lever.transform.position += Vector3.up * floorY;
            lever.GetComponent<SpriteRenderer>().enabled = false;
            var leverArt = Art(lever.transform, "Arte", "LD_Palanca_V2", new Vector3(0f, -0.75f, 0f), "Props", 2, true);
            var leverLight = Indicator(lights, "LuzPalanca", new Vector3(leverX - 0.3f, floorY + 0.35f, 0f), Red, 0.8f, 1.1f);
            // Panel eléctrico junto a la palanca (decoración, Nivel1Bunker.md §6B).
            Art(root, "PanelElectrico_Decor", "FG_Caja_Electrica", new Vector3(leverX + 1.4f, floorY + 1.7f, 0f), "Props", 0);

            // ---- Polea, cadena y contrapeso, colgados del techo junto a la puerta.
            var pulleyX = s6.XStart + SectionBuilders.S6CounterweightX;
            var pulleyTop = ceilingY - 0.1f;
            var pulley = Art(root, "Polea", "LD_Soporte_Contrapeso_V3", new Vector3(pulleyX, pulleyTop, 0f), "Props", 1).transform;
            var wheel = Art(pulley, "Rueda", "LD_Rueda_Contrapeso_V3", new Vector3(0f, -0.55f, 0f), "Props", 0, true);
            var chainX = pulleyX + ChainOffsetX;
            var chainTop = pulleyTop - ChainAxleDepth;
            var weightRest = floorY + WeightRestHeight;
            var chain = Art(root, "Cadena", "LD_Cadena_Contrapeso_V3", new Vector3(chainX, (chainTop + weightRest) / 2f, 0f), "Props", 0);
            chain.drawMode = SpriteDrawMode.Tiled;
            chain.size = new Vector2(chain.sprite.rect.width / chain.sprite.pixelsPerUnit, chainTop - weightRest);
            var weight = Art(root, "Contrapeso", "LD_Peso_Contrapeso_V3", new Vector3(chainX, weightRest, 0f), "Props", 2).transform;
            // Cable tenso de la polea al dintel y bloque de poleas sobre la puerta: transmiten el movimiento a la puerta.
            var cable = Art(root, "CableTenso", "LD_Cable_Transmision_V3", new Vector3((chainX + doorLeft + 0.4f) / 2f, chainTop + 0.05f, 0f), "Props", 0);
            cable.transform.localScale = new Vector3(Mathf.Max(0.5f, doorLeft + 0.4f - chainX) / cable.sprite.bounds.size.x, 1f, 1f);
            Art(root, "BloquePoleas", "LD_Anclaje_Puerta_V3", new Vector3(doorLeft + 0.55f, chainTop + 0.05f, 0f), "Props", 1);

            // ---- Puerta blindada: el colisionador del blockout se queda; el arte va en un hijo apoyado en el suelo.
            var doorSr = doorObject.GetComponent<SpriteRenderer>();
            doorSr.enabled = false;
            var doorArt = Art(doorObject.transform, "Arte", "LD_Puerta_Blindada_V2",
                new Vector3(-0.75f, -SectionBuilders.S6DoorHeight / 2f - 0.2f, 0f), "Props", 3, true);
            var rightPanel = Art(doorArt.transform, "PanelDerecho", "LD_Puerta_Blindada_V2",
                new Vector3(1.5f, 0f, 0f), "Props", 3, true);
            rightPanel.flipX = true;
            var door = doorObject.AddComponent<BlastDoor>();
            door.Configure(doorArt, doorArt.sprite, doorArt.sprite, doorArt.sprite, doorObject.GetComponents<Collider2D>());
            door.SetSlidingPanel(true, 3.6f);
            door.SetSecondPanel(rightPanel);
            var doorLight = Indicator(lights, "LuzPuerta", new Vector3(doorLeft - 0.35f, floorY + 2.6f, 0f), Red, 1.2f, 2.2f);
            // Lámpara de jaula junto a la puerta, con su luz ámbar parpadeante.
            Art(root, "LamparaJaula", "FG_Lampara_Jaula", new Vector3(doorLeft - 0.4f, floorY + 3.4f, 0f), "Props", 1);
            var lamp = SectionBuilders.PointLight(lights, "LuzLamparaJaula", doorLeft - 0.4f, floorY + 3.4f, Amber, 0.9f, 3.5f);
            lamp.gameObject.AddComponent<LightFlicker>().Configure(0.5f, 0.9f, 2f, 0.2f);

            // ---- Límite invisible al otro lado de la puerta: quien la atraviesa espera ahí a su compañero
            // (el exterior no se ve hasta la cinemática).
            var limit = new GameObject("LimiteSalida_S6") { layer = Layer.Ground };
            limit.transform.SetParent(root, false);
            limit.transform.position = new Vector3(doorRight + 0.25f, floorY + 2f, 0f);
            limit.AddComponent<BoxCollider2D>().size = new Vector2(0.5f, 4f);

            // ---- Lógica, arte y barra de progreso.
            var puzzle = root.gameObject.AddComponent<CounterweightPuzzle>();
            puzzle.Configure(Config(), plate, lever, door, doorLeft, doorRight, floorY);
            var visual = root.gameObject.AddComponent<CounterweightVisual>();
            visual.Configure(puzzle, plateArt, plateArt.sprite, plateArt.sprite,
                leverArt, leverArt.sprite, leverArt.sprite,
                pulley, weight, chain, chainTop, weightRest, plateLight, leverLight, doorLight);
            visual.SetContinuousMotion(true);
            visual.SetPulleyWheel(wheel.transform);
            root.gameObject.AddComponent<LastDawn.UI.CounterweightMessages>().Configure(puzzle);
            CoopBuilder.ProgressBar(root, puzzle, new Vector3((plateX + leverX) / 2f, floorY + 2.6f, 0f));
            return puzzle;
        }

        /// <summary>Pieza de arte. <paramref name="local"/>: posición relativa al padre (arte de un objeto con lógica);
        /// si no, posición en el mundo.</summary>
        static SpriteRenderer Art(Transform parent, string name, string piece, Vector3 position, string sortingLayer, int order,
            bool local = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            if (local) go.transform.localPosition = position;
            else go.transform.position = position;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = BunkerLayers.Load("Ascensor", piece);
            sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = order;
            if (sr.sprite == null) Debug.LogWarning($"Falta el sprite {piece} en Capas/Ascensor (ejecuta Tools/art/prepare_elevator_art.py)");
            return sr;
        }

        static Light2D Indicator(Transform parent, string name, Vector3 position, Color color, float intensity, float radius)
        {
            var l = SectionBuilders.PointLight(parent, name, position.x, position.y, color, intensity, radius);
            l.falloffIntensity = 0.7f;
            return l;
        }
    }
}
