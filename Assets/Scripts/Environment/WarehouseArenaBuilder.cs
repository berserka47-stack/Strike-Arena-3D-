using UnityEngine;

namespace StrikeArena.Environment
{
    // Visual blockout generator for the first warehouse environment.
    // Attach to an empty GameObject in a new Unity scene and press Play.
    public sealed class WarehouseArenaBuilder : MonoBehaviour
    {
        [SerializeField] private Vector3 arenaSize = new Vector3(42f, 9f, 30f);
        [SerializeField] private float pillarSpacing = 10f;

        private Material floorMaterial;
        private Material wallMaterial;
        private Material trimMaterial;
        private Material crateMaterial;
        private Material markingMaterial;
        private Material checkpointMaterial;

        private void Start()
        {
            CreateMaterials();
            BuildFloorAndWalls();
            BuildPillars();
            BuildCeilingBeams();
            BuildDecorativeStacks();
            BuildFloorMarkings();
            BuildChallengeCourse();
            BuildArenaSignage();
            BuildLighting();
        }

        private void CreateMaterials()
        {
            floorMaterial = MakeMaterial(new Color(0.12f, 0.15f, 0.18f));
            wallMaterial = MakeMaterial(new Color(0.19f, 0.23f, 0.27f));
            trimMaterial = MakeMaterial(new Color(0.04f, 0.55f, 0.68f));
            crateMaterial = MakeMaterial(new Color(0.28f, 0.32f, 0.35f));
            markingMaterial = MakeMaterial(new Color(0.92f, 0.72f, 0.18f));
            checkpointMaterial = MakeMaterial(new Color(0.05f, 0.72f, 0.86f));
        }

        private Material MakeMaterial(Color color)
        {
            var shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.color = color;
            return material;
        }

        private void BuildFloorAndWalls()
        {
            CreateBlock("Concrete Floor", new Vector3(0, -0.35f, 0),
                new Vector3(arenaSize.x, 0.7f, arenaSize.z), floorMaterial);

            CreateBlock("North Wall", new Vector3(0, arenaSize.y / 2f, arenaSize.z / 2f),
                new Vector3(arenaSize.x, arenaSize.y, 0.6f), wallMaterial);
            CreateBlock("South Wall", new Vector3(0, arenaSize.y / 2f, -arenaSize.z / 2f),
                new Vector3(arenaSize.x, arenaSize.y, 0.6f), wallMaterial);
            CreateBlock("East Wall", new Vector3(arenaSize.x / 2f, arenaSize.y / 2f, 0),
                new Vector3(0.6f, arenaSize.y, arenaSize.z), wallMaterial);
            CreateBlock("West Wall", new Vector3(-arenaSize.x / 2f, arenaSize.y / 2f, 0),
                new Vector3(0.6f, arenaSize.y, arenaSize.z), wallMaterial);

            CreateBlock("North Cyan Trim", new Vector3(0, 1.2f, arenaSize.z / 2f - 0.34f),
                new Vector3(arenaSize.x - 1f, 0.12f, 0.08f), trimMaterial);
        }

        private void BuildPillars()
        {
            for (float x = -arenaSize.x / 2f + pillarSpacing; x < arenaSize.x / 2f; x += pillarSpacing)
            {
                for (float z = -arenaSize.z / 2f + 2f; z < arenaSize.z / 2f; z += arenaSize.z - 4f)
                {
                    CreateBlock("Steel Support", new Vector3(x, arenaSize.y / 2f, z),
                        new Vector3(0.8f, arenaSize.y, 0.8f), trimMaterial);
                }
            }
        }

        private void BuildCeilingBeams()
        {
            CreateBlock("Ceiling", new Vector3(0, arenaSize.y + 0.2f, 0),
                new Vector3(arenaSize.x, 0.4f, arenaSize.z), wallMaterial);

            for (float z = -arenaSize.z / 2f + 4f; z < arenaSize.z / 2f; z += 8f)
            {
                CreateBlock("Ceiling Beam", new Vector3(0, arenaSize.y - 0.4f, z),
                    new Vector3(arenaSize.x, 0.35f, 0.45f), trimMaterial);
            }
        }

        private void BuildDecorativeStacks()
        {
            CreateStack(new Vector3(-12f, 0f, -7f), 2, 2);
            CreateStack(new Vector3(12f, 0f, 7f), 2, 2);
            CreateStack(new Vector3(-12f, 0f, 7f), 1, 2);
            CreateStack(new Vector3(12f, 0f, -7f), 1, 2);
        }

        private void CreateStack(Vector3 origin, int columns, int rows)
        {
            for (int x = 0; x < columns; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    var position = origin + new Vector3(x * 1.8f, 0.8f + y * 1.6f, 0);
                    CreateBlock("Decorative Storage Block", position,
                        new Vector3(1.6f, 1.5f, 1.6f), crateMaterial);
                }
            }
        }

        private void BuildFloorMarkings()
        {
            // Bright lane edges and center dashes make routes readable on mobile.
            float laneZ = -arenaSize.z * 0.22f;
            CreateBlock("Challenge Lane Left", new Vector3(-arenaSize.x * 0.34f, 0.015f, laneZ),
                new Vector3(0.12f, 0.03f, arenaSize.z * 0.42f), markingMaterial);
            CreateBlock("Challenge Lane Right", new Vector3(arenaSize.x * 0.34f, 0.015f, laneZ),
                new Vector3(0.12f, 0.03f, arenaSize.z * 0.42f), markingMaterial);

            for (int i = 0; i < 7; i++)
            {
                float z = -arenaSize.z * 0.38f + i * 2.1f;
                CreateBlock("Route Center Dash", new Vector3(0f, 0.02f, z),
                    new Vector3(0.18f, 0.035f, 1.0f), checkpointMaterial);
            }
        }

        private void BuildChallengeCourse()
        {
            // Non-violent movement obstacles for parkour and relay challenges.
            CreateBlock("Parkour Platform A", new Vector3(-8f, 0.45f, -2f),
                new Vector3(3.2f, 0.45f, 3.2f), checkpointMaterial);
            CreateBlock("Parkour Platform B", new Vector3(-3f, 0.9f, 2f),
                new Vector3(2.8f, 0.45f, 2.8f), crateMaterial);
            CreateBlock("Parkour Platform C", new Vector3(2f, 1.35f, -1f),
                new Vector3(2.8f, 0.45f, 2.8f), checkpointMaterial);
            CreateBlock("Parkour Platform D", new Vector3(7f, 0.65f, 3f),
                new Vector3(3.2f, 0.45f, 3.2f), crateMaterial);

            CreateBlock("Relay Checkpoint One", new Vector3(-15f, 2.2f, -9f),
                new Vector3(0.35f, 4.4f, 0.35f), checkpointMaterial);
            CreateBlock("Relay Checkpoint Two", new Vector3(15f, 2.2f, 9f),
                new Vector3(0.35f, 4.4f, 0.35f), checkpointMaterial);
        }

        private void BuildArenaSignage()
        {
            CreateSign("START", new Vector3(0f, 5.8f, -arenaSize.z / 2f + 1.2f), Vector3.zero);
            CreateSign("FINISH", new Vector3(0f, 5.8f, arenaSize.z / 2f - 1.2f), new Vector3(0f, 180f, 0f));
            CreateSign("TEAM RELAY", new Vector3(-arenaSize.x / 2f + 1.2f, 4.8f, 0f),
                new Vector3(0f, 90f, 0f));
        }

        private void CreateSign(string label, Vector3 position, Vector3 rotation)
        {
            var sign = new GameObject("Arena Sign - " + label);
            sign.transform.position = position;
            sign.transform.eulerAngles = rotation;
            var text = sign.AddComponent<TextMesh>();
            text.text = label;
            text.fontSize = 72;
            text.characterSize = 0.12f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = new Color(0.35f, 0.92f, 1f);
        }

        private void BuildLighting()
        {
            RenderSettings.ambientLight = new Color(0.28f, 0.31f, 0.36f);
            var lightRoot = new GameObject("Warehouse Lighting");
            for (float x = -arenaSize.x / 2f + 6f; x < arenaSize.x / 2f; x += 12f)
            {
                var lightObject = new GameObject("Ceiling Area Light");
                lightObject.transform.SetParent(lightRoot.transform);
                lightObject.transform.position = new Vector3(x, arenaSize.y - 1f, 0);
                var light = lightObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 18f;
                light.intensity = 2.2f;
                light.color = new Color(0.65f, 0.83f, 1f);
            }
        }

        private static void CreateBlock(string objectName, Vector3 position, Vector3 scale, Material material)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = objectName;
            block.transform.position = position;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
}
