using UnityEngine;

namespace StrikeArena.Environment
{
    /// <summary>
    /// Procedural village-style outdoor map for non-violent team challenges.
    /// Builds a small town with streets, homes, shops, a plaza, park, pond,
    /// gardens, trees, street lights and readable challenge checkpoints.
    /// </summary>
    public sealed class VillageArenaBuilder : MonoBehaviour
    {
        [Header("World size")]
        [SerializeField] private float worldSize = 180f;
        [SerializeField] private int houseRowsPerSide = 3;

        private Transform root;
        private Material grass, road, sidewalk, plasterA, plasterB, plasterC;
        private Material roof, darkRoof, wood, glass, trim, stone, water;
        private Material leafA, leafB, lampGlow, paint, flower, path;

        private void Start()
        {
            root = new GameObject("Village World - Generated").transform;
            root.SetParent(transform, false);
            CreateMaterials();
            BuildLandscape();
            BuildRoadNetwork();
            BuildCentralPlaza();
            BuildBuildings();
            BuildParkAndPond();
            BuildGardensAndTrees();
            BuildStreetFurniture();
            BuildVillageLandmarks();
            BuildChallengeRoute();
            BuildDistantHills();
            BuildLighting();
        }

        private Material Make(Color c, float smooth = 0f, bool emission = false)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            var m = new Material(s);
            m.color = c;
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (emission && m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", c * 1.4f);
            }
            return m;
        }

        private void CreateMaterials()
        {
            grass = Make(new Color(.25f,.42f,.22f));
            road = Make(new Color(.16f,.18f,.19f));
            sidewalk = Make(new Color(.57f,.55f,.48f));
            plasterA = Make(new Color(.82f,.70f,.52f));
            plasterB = Make(new Color(.72f,.78f,.72f));
            plasterC = Make(new Color(.79f,.62f,.48f));
            roof = Make(new Color(.32f,.16f,.12f));
            darkRoof = Make(new Color(.18f,.22f,.24f));
            wood = Make(new Color(.30f,.18f,.10f));
            glass = Make(new Color(.12f,.34f,.43f), .72f);
            trim = Make(new Color(.91f,.82f,.62f));
            stone = Make(new Color(.38f,.39f,.36f));
            water = Make(new Color(.08f,.34f,.43f), .82f);
            leafA = Make(new Color(.15f,.34f,.14f));
            leafB = Make(new Color(.27f,.43f,.17f));
            lampGlow = Make(new Color(1f,.72f,.30f), .2f, true);
            paint = Make(new Color(.92f,.76f,.22f));
            flower = Make(new Color(.88f,.38f,.48f));
            path = Make(new Color(.68f,.58f,.43f));
        }

        private GameObject Block(string n, Vector3 p, Vector3 s, Material m, Transform parent = null)
        {
            var o = GameObject.CreatePrimitive(PrimitiveType.Cube);
            o.name = n;
            o.transform.SetParent(parent != null ? parent : root, false);
            o.transform.localPosition = p;
            o.transform.localScale = s;
            var r = o.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = m;
            return o;
        }

        private GameObject Sphere(string n, Vector3 p, Vector3 s, Material m)
        {
            var o = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            o.name = n; o.transform.SetParent(root, false);
            o.transform.localPosition = p; o.transform.localScale = s;
            o.GetComponent<Renderer>().sharedMaterial = m;
            return o;
        }

        private void BuildLandscape()
        {
            Block("Village Meadow", new Vector3(0,-.65f,0), new Vector3(worldSize,.8f,worldSize), grass);
            // Soft edge berms and low hills make the town feel like a place, not a boxed arena.
            for (int i=0;i<16;i++)
            {
                float a = i * Mathf.PI * 2f / 16f;
                Vector3 p = new Vector3(Mathf.Sin(a)*82f, 1.5f, Mathf.Cos(a)*82f);
                Sphere("Distant green rise", p, new Vector3(34f,7f,25f), i%2==0?leafA:grass);
            }
        }

        private void BuildRoadNetwork()
        {
            // Main north-south and east-west streets, with sidewalks and lane details.
            Block("Main Street North South", new Vector3(0,.015f,0), new Vector3(13f,.12f,worldSize), road);
            Block("Main Street East West", new Vector3(0,.02f,0), new Vector3(worldSize,.13f,13f), road);
            Block("North Sidewalk West", new Vector3(-8f,.10f,0), new Vector3(2f,.20f,worldSize), sidewalk);
            Block("North Sidewalk East", new Vector3(8f,.10f,0), new Vector3(2f,.20f,worldSize), sidewalk);
            Block("East Sidewalk South", new Vector3(0,.10f,-8f), new Vector3(worldSize,.20f,2f), sidewalk);
            Block("East Sidewalk North", new Vector3(0,.10f,8f), new Vector3(worldSize,.20f,2f), sidewalk);
            for (int z=-78;z<=78;z+=9)
                Block("Road center dash", new Vector3(0,.09f,z), new Vector3(.22f,.025f,4f), paint);
            for (int x=-78;x<=78;x+=9)
                Block("Road center dash", new Vector3(x,.095f,0), new Vector3(4f,.025f,.22f), paint);

            // Four quiet residential lanes connect the blocks to the main streets.
            for (int side=-1;side<=1;side+=2)
            for (int lane=-1;lane<=1;lane+=2)
            {
                float x = side*34f, z = lane*34f;
                Block("Residential lane", new Vector3(x,.01f,z), new Vector3(7f,.10f,58f), road);
                Block("Residential lane", new Vector3(x,.01f,z), new Vector3(58f,.10f,7f), road);
            }
        }

        private void BuildCentralPlaza()
        {
            Block("Town Square paving", new Vector3(0,.16f,0), new Vector3(31f,.28f,31f), stone);
            Block("Plaza inner tile", new Vector3(0,.32f,0), new Vector3(22f,.08f,22f), sidewalk);
            Sphere("Plaza fountain basin", new Vector3(0,.62f,0), new Vector3(5.4f,.55f,5.4f), stone);
            Sphere("Fountain water", new Vector3(0,.91f,0), new Vector3(4.2f,.10f,4.2f), water);
            Block("Fountain column", new Vector3(0,1.45f,0), new Vector3(.65f,1.2f,.65f), trim);
            Sphere("Fountain top", new Vector3(0,2.15f,0), new Vector3(1.5f,.45f,1.5f), glass);
            CreateSign("VILLAGE SQUARE", new Vector3(0,4.6f,-13.8f), 0f, 0.12f);
            // Four planted corners.
            for (int x=-1;x<=1;x+=2)
            for (int z=-1;z<=1;z+=2)
            {
                Block("Square planter", new Vector3(x*12f,.55f,z*12f), new Vector3(3.2f,.7f,3.2f), wood);
                Sphere("Planter shrub", new Vector3(x*12f,1.5f,z*12f), new Vector3(2.5f,1.5f,2.5f), leafB);
            }
        }

        private void BuildBuildings()
        {
            // Homes sit along both sides of the four residential lanes.
            Material[] walls = { plasterA, plasterB, plasterC };
            int index=0;
            for (int row=0;row<houseRowsPerSide;row++)
            {
                float offset = 25f + row*24f;
                for (int sx=-1;sx<=1;sx+=2)
                for (int sz=-1;sz<=1;sz+=2)
                {
                    Vector3 p = new Vector3(sx*offset,0,sz*offset);
                    BuildHouse("Home "+(++index), p, walls[index%walls.Length], index%2==0);
                }
            }

            // Recognizable public buildings at the edge of the square.
            BuildPublicBuilding("Village Hall", new Vector3(-27f,0,0), new Vector3(15f,8f,18f), plasterB, roof);
            BuildShop("Corner Market", new Vector3(27f,0,0), plasterC);
            BuildShop("Bakery", new Vector3(0,0,27f), plasterA);
            BuildShop("Cafe", new Vector3(0,0,-27f), plasterB);
        }

        private void BuildHouse(string name, Vector3 p, Material wall, bool secondFloor)
        {
            var g = new GameObject(name); g.transform.SetParent(root,false); g.transform.localPosition=p;
            float h = secondFloor?7.2f:4.6f;
            Block(name+" walls", new Vector3(0,h*.5f,0), new Vector3(11f,h,9f), wall,g.transform);
            Block(name+" roof", new Vector3(0,h+.35f,0), new Vector3(12f,.8f,10f), roof,g.transform);
            Block(name+" front porch", new Vector3(0,.18f,-5.4f), new Vector3(4.2f,.35f,2.2f), stone,g.transform);
            Block(name+" door", new Vector3(0,1.25f,-4.58f), new Vector3(1.45f,2.5f,.16f), wood,g.transform);
            for (int side=-1;side<=1;side+=2)
            {
                Block(name+" window", new Vector3(side*3.2f,2.7f,-4.62f), new Vector3(1.9f,1.65f,.14f), glass,g.transform);
                Block(name+" window frame", new Vector3(side*3.2f,2.7f,-4.73f), new Vector3(2.15f,.12f,.12f), trim,g.transform);
                Block(name+" window sill", new Vector3(side*3.2f,1.82f,-4.73f), new Vector3(2.2f,.16f,.18f), trim,g.transform);
            }
            if (secondFloor)
            {
                Block(name+" upper window", new Vector3(0,5.7f,-4.62f), new Vector3(2.1f,1.35f,.14f), glass,g.transform);
                Block(name+" balcony", new Vector3(0,4.65f,-5.15f), new Vector3(4f,.18f,1.1f), wood,g.transform);
                for(int i=-2;i<=2;i++)
                    Block(name+" balcony rail",new Vector3(i*.8f,5.15f,-5.55f),new Vector3(.12f,.9f,.12f),trim,g.transform);
            }
            Block(name+" chimney", new Vector3(3.8f,h+1.3f,2.4f), new Vector3(1.1f,2.2f,1.1f), stone,g.transform);
            // Small garden fence and front gate.
            for(int i=-3;i<=3;i++)
                Block(name+" garden fence",new Vector3(i*1.1f,.55f,-8.5f),new Vector3(.12f,1.1f,.12f),wood,g.transform);
            Block(name+" gate left",new Vector3(-1.3f,.55f,-8.5f),new Vector3(.12f,1.1f,.12f),trim,g.transform);
            Block(name+" gate right",new Vector3(1.3f,.55f,-8.5f),new Vector3(.12f,1.1f,.12f),trim,g.transform);
        }

        private void BuildPublicBuilding(string name, Vector3 p, Vector3 size, Material wall, Material roofMat)
        {
            var g=new GameObject(name); g.transform.SetParent(root,false); g.transform.localPosition=p;
            Block(name+" body",new Vector3(0,size.y/2f,0),size,wall,g.transform);
            Block(name+" roof",new Vector3(0,size.y+.45f,0),new Vector3(size.x+1f,.9f,size.z+1f),roofMat,g.transform);
            Block(name+" entrance",new Vector3(0,1.6f,-size.z/2f-.1f),new Vector3(2.4f,3.2f,.2f),wood,g.transform);
            for(int i=-2;i<=2;i++)
                Block(name+" window",new Vector3(i*2.4f,4f,-size.z/2f-.12f),new Vector3(1.4f,1.8f,.14f),glass,g.transform);
            CreateSign("COMMUNITY HALL",p+new Vector3(0,size.y+1.2f,-size.z/2f-.25f),0f,.09f);
        }

        private void BuildShop(string name, Vector3 p, Material wall)
        {
            var g=new GameObject(name); g.transform.SetParent(root,false); g.transform.localPosition=p;
            Block(name+" body",new Vector3(0,2.6f,0),new Vector3(13f,5.2f,9f),wall,g.transform);
            Block(name+" roof",new Vector3(0,5.35f,0),new Vector3(14f,.65f,10f),darkRoof,g.transform);
            Block(name+" display window",new Vector3(0,2.5f,-4.62f),new Vector3(7f,2.2f,.16f),glass,g.transform);
            Block(name+" awning",new Vector3(0,4.05f,-5.2f),new Vector3(8f,.55f,1.4f),paint,g.transform);
            Block(name+" door",new Vector3(4.6f,1.3f,-4.65f),new Vector3(1.4f,2.6f,.16f),wood,g.transform);
            CreateSign(name.ToUpper(),p+new Vector3(0,5.1f,-5.35f),0f,.08f);
        }

        private void BuildParkAndPond()
        {
            Block("Village Park",new Vector3(55f,.08f,-48f),new Vector3(42f,.2f,38f),path);
            Block("Park lawn",new Vector3(55f,.2f,-48f),new Vector3(34f,.12f,30f),grass);
            // Curving-feel paths made from short rotated slabs.
            for(int i=0;i<8;i++)
            {
                float a=i*22f-77f;
                var slab=Block("Park stepping path",new Vector3(55f,.32f,-48f)+new Vector3(Mathf.Sin(a*Mathf.Deg2Rad)*12f,0,Mathf.Cos(a*Mathf.Deg2Rad)*12f),new Vector3(3f,.16f,3f),sidewalk);
                slab.transform.localRotation=Quaternion.Euler(0,a,0);
            }
            Sphere("Pond",new Vector3(55f,.42f,-48f),new Vector3(13f,.35f,9f),water);
            Block("Pond footbridge",new Vector3(55f,1.1f,-48f),new Vector3(17f,.35f,2.2f),wood);
            for(int i=0;i<5;i++)
                Block("Park bench seat",new Vector3(39f+i*8f,.8f,-30f),new Vector3(3.2f,.25f,.8f),wood);
            CreateSign("VILLAGE PARK",new Vector3(55f,3.8f,-68f),0f,.10f);
        }

        private void BuildGardensAndTrees()
        {
            // Small orchard plots around the outer homes.
            for(int i=0;i<22;i++)
            {
                float a=i*2.399f;
                float radius=62f+(i%3)*4f;
                Vector3 p=new Vector3(Mathf.Cos(a)*radius,0,Mathf.Sin(a)*radius);
                if(Mathf.Abs(p.x)<17f || Mathf.Abs(p.z)<17f) continue;
                Tree(p, i%2==0);
            }
            for(int i=-3;i<=3;i++)
            {
                Tree(new Vector3(i*10f,0,-16f),i%2==0);
                Tree(new Vector3(i*10f,0,16f),i%2!=0);
            }
            for(int i=0;i<12;i++)
            {
                float x=38f+(i%4)*8f, z=30f+(i/4)*7f;
                Sphere("Flower bed",new Vector3(x,.55f,z),new Vector3(2f,.6f,2f),flower);
            }
        }

        private void Tree(Vector3 p,bool alternate)
        {
            Block("Tree trunk",p+new Vector3(0,2f,0),new Vector3(.8f,4f,.8f),wood);
            Sphere("Tree crown",p+new Vector3(0,5f,0),new Vector3(5f,5.5f,5f),alternate?leafA:leafB);
        }

        private void BuildStreetFurniture()
        {
            // Warm streetlights along the main streets.
            for(int z=-72;z<=72;z+=24)
            {
                StreetLamp(new Vector3(-10f,0,z));
                StreetLamp(new Vector3(10f,0,z));
            }
            for(int x=-72;x<=72;x+=24)
            {
                StreetLamp(new Vector3(x,0,-10f));
                StreetLamp(new Vector3(x,0,10f));
            }
            for(int i=-2;i<=2;i++)
            {
                Block("Square bench",new Vector3(i*5f,.8f,-17f),new Vector3(3.4f,.25f,.8f),wood);
            }
        }

        private void StreetLamp(Vector3 p)
        {
            Block("Street lamp pole",p+new Vector3(0,3.2f,0),new Vector3(.22f,6.4f,.22f),stone);
            Block("Street lamp arm",p+new Vector3(.8f,6.2f,0),new Vector3(1.8f,.18f,.18f),stone);
            Sphere("Warm lamp",p+new Vector3(1.55f,6f,0),new Vector3(.65f,.45f,.65f),lampGlow);
            // Emissive lamp globe keeps the street readable without dozens of costly point lights.
        }


        private void BuildVillageLandmarks()
        {
            // Small bus stop at the village entrance.
            Block("Bus stop platform",new Vector3(-57f,.35f,67f),new Vector3(12f,.35f,5f),stone);
            Block("Bus shelter roof",new Vector3(-57f,3.4f,67f),new Vector3(12f,.35f,5f),darkRoof);
            for(int x=-1;x<=1;x+=2)
            {
                Block("Bus shelter post",new Vector3(-57f+x*5f,1.8f,67f),new Vector3(.22f,3.2f,.22f),wood);
                Block("Bus shelter glass",new Vector3(-57f+x*2.5f,1.8f,67f),new Vector3(.12f,2.7f,3.8f),glass);
            }
            CreateSign("BUS STOP",new Vector3(-57f,4.7f,64f),0f,.10f);

            // Children's play area: slide, climbing frame and swings.
            Block("Playground safety floor",new Vector3(56f,.35f,20f),new Vector3(27f,.25f,22f),path);
            Block("Playground green mat",new Vector3(56f,.50f,20f),new Vector3(23f,.10f,18f),grass);
            Block("Slide platform",new Vector3(50f,2.2f,17f),new Vector3(3f,.35f,3f),paint);
            Block("Slide ramp",new Vector3(50f,1.1f,14f),new Vector3(2.8f,.18f,6.5f),glass);
            Block("Slide ladder",new Vector3(47.8f,1.2f,17f),new Vector3(.18f,2.4f,3f),wood);
            Block("Swing top bar",new Vector3(62f,4.2f,23f),new Vector3(9f,.25f,.25f),wood);
            for(int x=-1;x<=1;x+=2)
                Block("Swing support",new Vector3(62f+x*4f,2.2f,23f),new Vector3(.25f,4.4f,.25f),wood);
            for(int i=-1;i<=1;i+=2)
            {
                Block("Swing rope",new Vector3(62f+i*1.6f,2.8f,23f),new Vector3(.08f,2.5f,.08f),trim);
                Block("Swing seat",new Vector3(62f+i*1.6f,1.45f,23f),new Vector3(1.2f,.18f,.65f),paint);
            }
            CreateSign("PLAYGROUND",new Vector3(56f,4.5f,8f),0f,.09f);

            // A traditional village well and a small produce market.
            Sphere("Old stone well",new Vector3(-46f,.9f,42f),new Vector3(4.4f,1.8f,4.4f),stone);
            Sphere("Well water",new Vector3(-46f,1.85f,42f),new Vector3(3.2f,.12f,3.2f),water);
            Block("Well roof support left",new Vector3(-48f,3.1f,42f),new Vector3(.18f,3.2f,.18f),wood);
            Block("Well roof support right",new Vector3(-44f,3.1f,42f),new Vector3(.18f,3.2f,.18f),wood);
            Block("Well canopy",new Vector3(-46f,4.8f,42f),new Vector3(5.5f,.35f,4.8f),roof);
            CreateSign("OLD VILLAGE WELL",new Vector3(-46f,6f,37f),0f,.065f);

            for(int i=0;i<4;i++)
            {
                float x=31f+i*5.5f;
                Block("Market stall counter",new Vector3(x,.95f,45f),new Vector3(4.5f,1.2f,3.2f),wood);
                Block("Market stall canopy",new Vector3(x,3.1f,45f),new Vector3(5f,.25f,4f),i%2==0?paint:plasterC);
                for(int side=-1;side<=1;side+=2)
                    Block("Market stall post",new Vector3(x+side*2.2f,2f,45f),new Vector3(.15f,2.2f,.15f),wood);
                for(int j=0;j<3;j++)
                    Sphere("Produce display",new Vector3(x-1.2f+j*1.2f,1.75f,44.5f),new Vector3(.65f,.65f,.65f),j%2==0?flower:leafB);
            }
            CreateSign("FARMERS MARKET",new Vector3(39f,4.5f,40f),0f,.085f);

            // Community notice board and a small outdoor gathering stage.
            Block("Notice board legs",new Vector3(-32f,1.5f,-33f),new Vector3(4f,3f,.25f),wood);
            Block("Notice board panel",new Vector3(-32f,3.2f,-33f),new Vector3(5.5f,1.5f,.35f),trim);
            CreateSign("COMMUNITY EVENTS",new Vector3(-32f,3.2f,-33.25f),0f,.055f);
            Block("Village stage",new Vector3(30f,.8f,-52f),new Vector3(17f,1.2f,9f),wood);
            Block("Stage backdrop",new Vector3(30f,4.2f,-56f),new Vector3(17f,6.8f,.6f),plasterB);
            for(int i=-3;i<=3;i++)
                Sphere("Stage light",new Vector3(30f+i*2.1f,7.8f,-55.5f),new Vector3(.45f,.45f,.45f),lampGlow);
            CreateSign("VILLAGE FESTIVAL",new Vector3(30f,5.1f,-56.4f),0f,.11f);
        }

        private void BuildChallengeRoute()
        {
            Vector3[] points={
                new Vector3(-43f,.25f,-43f),new Vector3(-22f,.25f,-43f),
                new Vector3(-22f,.25f,22f),new Vector3(22f,.25f,22f),
                new Vector3(43f,.25f,43f),new Vector3(55f,.25f,-48f)
            };
            for(int i=0;i<points.Length;i++)
            {
                Sphere("Challenge checkpoint "+(i+1),points[i]+Vector3.up*1.4f,new Vector3(2.2f,2.2f,2.2f),lampGlow);
                CreateSign("CHECKPOINT "+(i+1),points[i]+new Vector3(0,3.4f,0),0f,.055f);
            }
            CreateSign("START",new Vector3(-43f,3.4f,-43f),0f,.08f);
            CreateSign("FINISH",new Vector3(55f,3.4f,-48f),0f,.08f);
        }

        private void BuildDistantHills()
        {
            for(int i=0;i<12;i++)
            {
                float a=i*Mathf.PI*2f/12f;
                Vector3 p=new Vector3(Mathf.Sin(a)*94f,3f,Mathf.Cos(a)*94f);
                Sphere("Far hillside",p,new Vector3(42f,14f,32f),i%2==0?leafA:leafB);
            }
        }

        private void BuildLighting()
        {
            RenderSettings.ambientLight=new Color(.55f,.57f,.50f);
            RenderSettings.fog=true;
            RenderSettings.fogColor=new Color(.63f,.70f,.72f);
            RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogStartDistance=95f;
            RenderSettings.fogEndDistance=190f;
            var sun=new GameObject("Village Sun").AddComponent<Light>();
            sun.type=LightType.Directional; sun.intensity=1.15f;
            sun.color=new Color(1f,.88f,.72f);
            sun.transform.rotation=Quaternion.Euler(48f,-32f,0f);
            sun.transform.SetParent(root,false);
        }

        private void CreateSign(string label,Vector3 position,float yaw,float size)
        {
            var o=new GameObject("Sign - "+label); o.transform.SetParent(root,false);
            o.transform.localPosition=position; o.transform.localRotation=Quaternion.Euler(0,yaw,0);
            var t=o.AddComponent<TextMesh>(); t.text=label; t.fontSize=64;
            t.characterSize=size; t.anchor=TextAnchor.MiddleCenter;
            t.alignment=TextAlignment.Center; t.color=new Color(.98f,.88f,.58f);
        }
    }
}
