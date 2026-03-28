using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MapControllerAI : Singleton<MapControllerAI>
{
    //PART 1
    // Region 1: Constants
    #region CONSTANTS
    private const float WIDTH = 18f;
    private const int FRAME_BREAK_INTERVAL = 5; // Objects per frame

    // Y Positions
    private const float GROUND_Y = -4.7f;
    private const float WATER_Y = -5f;
    private readonly float[] PLATFORM_Y = { -2.18f, -0.18f, 1.8f };
    private readonly float[] SOOT_Y = { -4f, -1.6f, 0.6f, 2.5f };
    private const float ENEMY_FLOOR0_Y = -3.85f;
    private const float ENEMY_FLOOR1_Y = -1.5f;
    private const float ENEMY_FLOOR2_Y = 0.5f;
    private const float ENEMY_FLOOR3_Y = 2.5f;
    private const float ITEM_FLOOR0_Y = -3.7f;
    private const float ITEM_FLOOR1_Y = -1.3f;
    private const float ITEM_FLOOR2_Y = 0.8f;
    private const float ITEM_FLOOR3_Y = 2.5f;
    bool _isGenerating = false;
    #endregion
    List<ObjectSpawn> objects = new List<ObjectSpawn>(50);
    // Region 2: Data Structures
    #region DATA_STRUCTURES
    public class ObjectSpawn
    {
        public string tag;
        public Vector3 pos;
        public ObjectSpawn(string tag, Vector3 pos)
        {
            this.tag = tag;
            this.pos = pos;
        }
    }

    public class MapData
    {
        public GameObject parent;
        public List<GameObject> children = new List<GameObject>();
    }
    #endregion

    //PART 2
    // Region 3: Core Systems
    #region CORE_SYSTEMS
    private Queue<MapData> mapdataList = new Queue<MapData>();

    public override void Awake()
    {
        MakeSingleton(false);
    }
    public override void Start()
    {
        Random.InitState(System.DateTime.Now.Millisecond);
        //GenerateInitialMap(-WIDTH, TypeMapConst.GROUND_SRART);
        GenerateInitialMap(0, TypeMapConst.GROUND_SRART);
        for (int i = 1; i < 4; i++)
        {
            string tag = Random.value < 0.5f ? TypeMapConst.GROUND_PLATFROM : TypeMapConst.GROUND_EMPTY;
            GenerateInitialMap(i * WIDTH, tag);
        }
    }
    void Update()
    {
        if (mapdataList.Count == 0) return;
        MapData firstMap = mapdataList.Peek();
        if (firstMap != null && firstMap.parent.transform.position.x <= -22f && !_isGenerating)
        {
            StartCoroutine(RecycleAndGenerateNewMap());
        }

    }

    void GenerateInitialMap(float xPosition, string tag)
    {
        MapData map = new MapData
        {
            parent = ObjectPoolManager.Ins.SpawnFromPool("EmptyObject", Vector3.zero, Quaternion.identity),
            children = new List<GameObject>()
        };

        
        CreateMap(map.parent, map.children, tag);
        map.parent.transform.position = new Vector3(xPosition, 0, 0);
        mapdataList.Enqueue(map);
    }
    void CreateMap(GameObject parent, List<GameObject> children, string tag)
    {
        var objectsToSpawn = GenerateMapData(tag);
        foreach (var objData in objectsToSpawn)
        {
            var obj = ObjectPoolManager.Ins.SpawnFromPool(objData.tag, objData.pos, Quaternion.identity);
            if (obj != null)
            {
                obj.transform.SetParent(parent.transform, false);
                children.Add(obj);
            }
        }
    }
    #endregion
    //PART 3
    // Region 4: Optimized Map Generation
    #region MAP_GENERATION
    IEnumerator RecycleAndGenerateNewMap()
    {
        if (_isGenerating || !ObjectPoolManager.Ins) yield break;

        _isGenerating = true;
        try
        {
            // Phase 1: Recycle
            if (mapdataList.Count > 0)
            {
                var oldMap = mapdataList.Dequeue();
                yield return StartCoroutine(SafeDestroyMap(oldMap));
            }

            // Phase 2: Generate
            var newMap = new MapData
            {
                parent = ObjectPoolManager.Ins.SpawnFromPool("EmptyObject", Vector3.zero, Quaternion.identity),
                children = new List<GameObject>()
            };

            newMap.parent.SetActive(false);
            yield return StartCoroutine(GenerateMapContents(newMap));

            // Phase 3: Position
            float lastX = mapdataList.Count > 0 ?
                mapdataList.Last().parent.transform.position.x + WIDTH :
                WIDTH * 2f;

            newMap.parent.transform.position = new Vector3(lastX, 0, 0);
            newMap.parent.SetActive(true);
            mapdataList.Enqueue(newMap);
        }
        finally
        {
            _isGenerating = false;
        }
    }

    IEnumerator GenerateMapContents(MapData map)
    {
        string mapType = GetRandomMapType();
        var objectsToSpawn = GenerateMapData(mapType);

        for (int i = 0; i < objectsToSpawn.Count; i++)
        {
            var objData = objectsToSpawn[i];
            var obj = ObjectPoolManager.Ins.SpawnFromPool(objData.tag, objData.pos, Quaternion.identity);

            if (obj != null)
            {
                obj.transform.SetParent(map.parent.transform, false);
                map.children.Add(obj);
            }

            if (i % FRAME_BREAK_INTERVAL == 0)
                yield return null;
        }
    }
    #endregion

    //PART 4
    // Region 5: Optimized Helpers
    #region HELPERS
    private IEnumerator SafeDestroyMap(MapData map)
    {
        if (map?.children == null) yield break;

        int count = 0;
        foreach(var child in  map.children)
        {
            count++;
            if (child != null && child.transform.parent == map.parent.transform)
            {
                child.transform.SetParent(null);
                ObjectPoolManager.Ins.ReturnToPool(child);

                if (count % FRAME_BREAK_INTERVAL == 0)
                    yield return null;
            }
        }
        map.children = null;
        if (map.parent != null)
        {
            ObjectPoolManager.Ins.ReturnToPool(map.parent);
        }
    }

    private string GetRandomMapType()
    {
        float rand = Random.value;
        return rand switch
        {
            < 0.5f => TypeMapConst.GROUND_PLATFROM,
            < 0.75f => TypeMapConst.GROUND_EMPTY,
            < 0.9f => TypeMapConst.GROUND_WATER,
            _ => TypeMapConst.WATER_PLATFORM
        };
    }
    #endregion
    //PART 5
    // Region 6: Spawn Optimization
    #region SPAWN_OPTIMIZATION

    private ObjectSpawn RandomEnemy(float x, int floor)
    {
        string[] enemies = { "SlimePink", "Goblin", "Trunk" };
        return new ObjectSpawn(
            enemies[Random.Range(0, enemies.Length)],
            new Vector3(x, GetEnemyYPos(floor), 0)
        );
    }
    #endregion
    //PART 6


    private float GetEnemyYPos(int floor)//V
    {
        switch (floor)
        {
            case 0: return ENEMY_FLOOR0_Y;
            case 1: return ENEMY_FLOOR1_Y;
            case 2: return ENEMY_FLOOR2_Y;
            case 3: return ENEMY_FLOOR3_Y;
            default: return 0f;
        }
    }

    // Region: Item Spawn Optimization
    #region ITEM_SPAWN
    private ObjectSpawn RandomItem(float xPos, int floor)
    {
        // 1. Mảng item types (đã bỏ static)
        string[] ITEM_TYPES = { "Magnet", "Clover" };

        // 2. Tính toán Y position
        float yPos = GetItemYPosition(floor);

        // 3. Xác suất spawn 
        float[] probabilities = { 0.5f, 0.5f };
        float randomValue = Random.value;

        // 4. Lựa chọn item type
        string selectedType = ITEM_TYPES[0];
        float cumulative = 0f;

        for (int i = 0; i < probabilities.Length; i++)
        {
            cumulative += probabilities[i];
            if (randomValue <= cumulative)
            {
                selectedType = ITEM_TYPES[i];
                break;
            }
        }

        // 5. Thêm offset ngẫu nhiên
        float xOffset = Random.Range(-0.3f, 0.3f);

        return new ObjectSpawn(
            selectedType,
            new Vector3(xPos + xOffset, yPos, 0)
        );
    }

    private float GetItemYPosition(int floor)
    {
        // Sử dụng hệ thống Y position đã tối ưu trong constants
        return floor switch
        {
            0 => ITEM_FLOOR0_Y,
            1 => ITEM_FLOOR1_Y,
            2 => ITEM_FLOOR2_Y,
            3 => ITEM_FLOOR3_Y,
            _ => GROUND_Y + 1f // Fallback position
        };
    }
    #endregion
    List<ObjectSpawn> GenerateMapData(string tag)
    {

        objects.Clear();
        switch (tag)
        {
            case TypeMapConst.GROUND_PLATFROM: //V
                {
                    ObjectSpawn ground1 = new ObjectSpawn("ground", new Vector3(-4.5f, -4.7f, 0f));
                    ObjectSpawn ground2 = new ObjectSpawn("ground", new Vector3(4.5f, -4.7f, 0f));
                    objects.Add(ground1);
                    objects.Add(ground2);
                    int rand_numberoffloor = Random.Range(1, 4);
                    for (int floor = 1; floor <= rand_numberoffloor; floor++)
                    {
                        SpawnObjectInGroundPlatform(objects, floor);
                    }
                    int randObjectOnGround = Random.Range(1, 3);
                    if (randObjectOnGround == 1)
                    {
                        ObjectSpawn obj = RandomObject(0, -3f, 4f);
                        if (obj != null)
                        {
                            if (obj.tag == "Soot")
                            {
                                SpawnSoot(objects, Random.Range(2, 7), obj.pos.x, GetSootYPosition(0));
                            }
                            else
                            {
                                objects.Add(obj);
                            }
                        }
                    }
                    else if (randObjectOnGround == 2)
                    {
                        ObjectSpawn obj1 = RandomObject(0, -6f, -2f);
                        if (obj1 != null)
                        {
                            if (obj1.tag == "Soot")
                            {
                                SpawnSoot(objects, Random.Range(2, 9), -6f, GetSootYPosition(0));
                            }
                            else
                            { objects.Add(obj1); }
                        }
                        ObjectSpawn obj2 = RandomObject(0, 0f, 5f);

                        if (obj2 != null)
                        {
                            if (obj2.tag == "Soot")
                            {
                                SpawnSoot(objects, Random.Range(2, 9), 0f, GetSootYPosition(0));
                            }
                            else
                            { objects.Add(obj2); }
                        }
                    }
                    break;
                }
            case TypeMapConst.GROUND_WATER://V
                {
                    bool waterOnLeft = Random.value < 0.5f;

                    if (waterOnLeft)
                    {
                        objects.Add(new ObjectSpawn("water", new Vector3(-4.5f, WATER_Y, 0)));
                        objects.Add(new ObjectSpawn("ground", new Vector3(4.5f, GROUND_Y, 0)));
                        GenerateGroundWater(objects, true);
                    }
                    else
                    {
                        objects.Add(new ObjectSpawn("water", new Vector3(4.5f, WATER_Y, 0)));
                        objects.Add(new ObjectSpawn("ground", new Vector3(-4.5f, GROUND_Y, 0)));
                        GenerateGroundWater(objects, false);
                    }

                    break;
                }
            case TypeMapConst.GROUND_EMPTY: // Ground + item || obstacle....
                {
                    ObjectSpawn ground1 = new ObjectSpawn("ground", new Vector3(-4.5f, -4.7f, 0f));
                    ObjectSpawn ground2 = new ObjectSpawn("ground", new Vector3(4.5f, -4.7f, 0f));
                    objects.Add(ground1);
                    objects.Add(ground2);

                    SpawnObjectInGroundEmpty(objects, -3f, -1f);
                    SpawnObjectInGroundEmpty(objects, 2f, 4.5f);

                    break;
                }
            case TypeMapConst.WATER_PLATFORM:
                {

                    ObjectSpawn water1 = new ObjectSpawn("water", new Vector3(-4.5f, -5f, 0f));
                    ObjectSpawn water2 = new ObjectSpawn("water", new Vector3(4.5f, -5f, 0f));
                    objects.Add(water1);
                    objects.Add(water2);

                    int rand_numberofFloor = Random.Range(1, 4);
                    switch (rand_numberofFloor)
                    {
                        case 1:
                            {
                                int rand = Random.Range(1, 4); // 1: short, 2: short + medium , 3: short + long
                                switch (rand)
                                {
                                    case 1:
                                        {
                                            bool isSpawnObj;
                                            for (int i = 0; i < 4; i++)
                                            {
                                                isSpawnObj = Random.value < (i * 0.3f);
                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(-8f + i * 5.5f, -2.18f, 0), isSpawnObj);
                                            }
                                            break;
                                        }
                                    case 2:
                                        {
                                            int rand_posMedium = Random.Range(1, 4);// 1: left, 2: mid, 3: right
                                            if (rand_posMedium == 1)
                                            {

                                                SpawnPlatformAnyWhere(objects, 1, "medium", new Vector3(-5f, -2.18f, 0f), false);
                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(1.35f, -2.18f, 0f), true);
                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(6.55f, -2.18f, 0f), true);
                                            }
                                            else if (rand_posMedium == 2)
                                            {

                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(-6f, -2.18f, 0f), false);
                                                SpawnPlatformAnyWhere(objects, 1, "medium", new Vector3(0f, -2.18f, 0f), true);
                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(6f, -2.18f, 0f), true);
                                            }
                                            else if (rand_posMedium == 3)
                                            {

                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(-1.35f, -2.18f, 0f), false);
                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(-6.55f, -2.18f, 0f), true);
                                                SpawnPlatformAnyWhere(objects, 1, "medium", new Vector3(5f, -2.18f, 0f), true);
                                            }
                                            break;
                                        }
                                    case 3:
                                        {
                                            int rand_posLong = Random.Range(1, 3); // 1: mid, 2: right.
                                            if (rand_posLong == 1)
                                            {
                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(-7f, -2.18f, 0f), true);
                                                SpawnPlatformAnyWhere(objects, 1, "long", new Vector3(0f, -2.18f, 0f), true);
                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(7f, -2.18f, 0f), true);

                                            }
                                            else if (rand_posLong == 2)
                                            {
                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(-8f, -2.18f, 0f), false);
                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(-2.75f, -2.18f, 0f), true);
                                                SpawnPlatformAnyWhere(objects, 1, "long", new Vector3(5f, -2.18f, 0f), true);
                                            }
                                            break;
                                        }
                                    default:
                                        {
                                            break;
                                        }
                                }
                                break;
                            }
                        case 2:
                            {
                                //floor1

                                string typePlatform = GetRandomPlatformType();
                                switch (typePlatform)
                                {
                                    case "short":
                                        {
                                            int rand_numberofPlat = Random.Range(2, 4);

                                            for (int i = 0; i < rand_numberofPlat; i++)
                                            {
                                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(-8 + i * 5.5f, -2.18f, 0f), false);
                                            }
                                            break;
                                        }
                                    case "medium":
                                        {
                                            int rand_numberofPlat = Random.Range(1, 3);
                                            bool isSpawnObj = Random.value < 0.7f;

                                            for (int i = 0; i < rand_numberofPlat; i++)
                                            {
                                                SpawnPlatformAnyWhere(objects, 1, "medium", new Vector3(-7f + i * 7f, -2.18f, 0), isSpawnObj);
                                            }
                                            break;
                                        }
                                    case "long":
                                        {
                                            int rand_numberofPlat = Random.Range(1, 3);
                                            bool isSpawnObj = Random.value < 0.45f;

                                            SpawnPlatformAnyWhere(objects, 1, "long", new Vector3(Random.Range(-6f, -4f), -2.18f, 0f), isSpawnObj);
                                            break;
                                        }
                                    default:
                                        break;
                                }



                                //floor2

                                string rand_typePlat = GetRandomPlatformType();
                                switch (rand_typePlat)
                                {
                                    case "short":
                                        {
                                            bool isSpawnObj = Random.value < 0.45f;

                                            for (int i = 0; i < 2; i++)
                                            {
                                                SpawnPlatformAnyWhere(objects, 2, "short", new Vector3(2f + i * 5f, -0.18f, 0), isSpawnObj);
                                            }
                                            break;
                                        }
                                    case "medium":
                                        {
                                            bool isSpawnObj = Random.value < 0.7f;

                                            SpawnPlatformAnyWhere(objects, 2, "medium", new Vector3(4f, -0.18f, 0f), isSpawnObj);
                                            break;
                                        }
                                    case "long":
                                        {
                                            bool isSpawnObj = Random.value < 0.45f;

                                            SpawnPlatformAnyWhere(objects, 2, "long", new Vector3(Random.Range(3f, 4f), -0.18f, 0f), isSpawnObj);
                                            break;
                                        }
                                    default: break;
                                }
                                break;

                            }
                        case 3:
                            {
                                //floor1
                                string rand_typePlat = GetRandomPlatformType();
                                bool isSpawnObj = Random.value < 0.2f;
                                switch (rand_typePlat)
                                {
                                    case "short":
                                        {



                                            SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(-8f, -2.18f, 0), isSpawnObj);
                                            break;
                                        }
                                    case "medium":
                                        {


                                            SpawnPlatformAnyWhere(objects, 1, "medium", new Vector3(-6f, -2.18f, 0f), isSpawnObj);
                                            break;
                                        }
                                    case "long":
                                        {


                                            SpawnPlatformAnyWhere(objects, 1, "long", new Vector3(Random.Range(-7f, -5f), -2.18f, 0f), isSpawnObj);
                                            break;
                                        }
                                    default: break;
                                }
                                //floor2
                                string rand_typePlat2 = GetRandomPlatformType();
                                bool isSpawnObj2 = Random.value < 0.7f;
                                switch (rand_typePlat2)
                                {
                                    case "short":
                                        {

                                            SpawnPlatformAnyWhere(objects, 2, "short", new Vector3(-3.5f, -0.18f, 0), isSpawnObj2);
                                            break;
                                        }
                                    case "medium":
                                        {

                                            SpawnPlatformAnyWhere(objects, 2, "medium", new Vector3(-2f, -0.18f, 0f), isSpawnObj2);
                                            break;
                                        }
                                    case "long":
                                        {
                                            SpawnPlatformAnyWhere(objects, 2, "long", new Vector3(1f, -0.18f, 0f), isSpawnObj2);
                                            break;
                                        }
                                    default: break;
                                }

                                //floor3

                                string rand_typePlat3 = GetRandomPlatformType();
                                bool isSpawnObj3 = Random.value < 0.7f;
                                switch (rand_typePlat3)
                                {
                                    case "short":
                                        {

                                            SpawnPlatformAnyWhere(objects, 3, "short", new Vector3(1f, 1.8f, 0), isSpawnObj3);
                                            break;
                                        }
                                    case "medium":
                                        {
                                            SpawnPlatformAnyWhere(objects, 3, "medium", new Vector3(Random.Range(1f, 2f), 1.8f, 0f), isSpawnObj3);
                                            break;
                                        }
                                    case "long":
                                        {

                                            SpawnPlatformAnyWhere(objects, 3, "long", new Vector3(Random.Range(1f, 3f), 1.8f, 0f), isSpawnObj3);
                                            break;
                                        }
                                }
                                break;
                            }
                        default:
                            break;
                    }
                    break;
                }
            case TypeMapConst.GROUND_SRART:
                {
                    ObjectSpawn ground1 = new ObjectSpawn("ground", new Vector3(-4.5f, -4.7f, 0f));
                    ObjectSpawn ground2 = new ObjectSpawn("ground", new Vector3(4.5f, -4.7f, 0f));
                    objects.Add(ground1); objects.Add(ground2);
                    break;
                }
            default:
                break;
        }
        return objects;
    }
    void SpawnObjectInGroundPlatform(List<ObjectSpawn> queue, int floor)
    {
        if (queue == null || floor < 1 || floor > 3)
        {
            return;
        }
        string typeplatform = GetRandomPlatformType();
        float ySoot = GetSootYPosition(floor);
        float y = GetFloorYPosition(floor);

        if (typeplatform == "short")
        {
            int randamountplatform = Random.Range(1, 3);
            Vector3 pos1 = Vector3.zero;
            if (floor == 1)
            { pos1 = new Vector3(Random.Range(-4f, -2f), y, 0f); }
            else if (floor == 2)
            { pos1 = new Vector3(Random.Range(-3f, 2f), y, 0f); }
            else if (floor == 3)
            { pos1 = new Vector3(Random.Range(-1f, 0f), y, 0f); }

            Vector3 pos2 = Vector3.zero;
            if (floor == 1)
            { pos2 = new Vector3(Random.Range(2f, 4f), y, 0f); }
            else if (floor == 2)
            { pos2 = new Vector3(Random.Range(2f, 3f), y, 0f); }
            else if (floor == 3)
            { pos2 = new Vector3(Random.Range(4f, 5f), y, 0f); }

            if (randamountplatform == 1)
            {
                ObjectSpawn plat1 = new ObjectSpawn("PlatformShort", pos1);
                queue.Add(plat1);
                ObjectSpawn obj = RandomObject(floor, plat1.pos.x - 1f, plat1.pos.x + 1f);
                if (obj != null)
                {
                    if (obj.tag == "Soot")
                    {
                        SpawnSoot(queue, Random.Range(2, 5), plat1.pos.x - 1.2f, ySoot);
                    }
                    else
                    { queue.Add(obj); }
                }

            }
            else if (randamountplatform == 2)
            {

                ObjectSpawn plat1 = new ObjectSpawn("PlatformShort", pos1);
                queue.Add(plat1);
                ObjectSpawn plat2 = new ObjectSpawn("PlatformShort", pos2);
                queue.Add(plat2);
                ObjectSpawn obj = RandomObject(floor, plat1.pos.x - 1f, plat1.pos.x + 1f);
                if (obj != null)
                {
                    if (obj.tag == "Soot")
                    {
                        SpawnSoot(queue, Random.Range(2, 5), plat1.pos.x - 1.2f, ySoot);
                    }
                    else
                    { queue.Add(obj); }
                }



                ObjectSpawn obj2 = RandomObject(floor, plat2.pos.x - 1f, plat2.pos.x + 1f);
                if (obj2 != null)
                {
                    if (obj2.tag == "Soot")
                    {
                        SpawnSoot(queue, Random.Range(2, 5), plat2.pos.x - 1.2f, ySoot);
                    }
                    else
                    { queue.Add(obj2); }
                }

            }
        }
        else if (typeplatform == "medium")
        {
            Vector3 pos = Vector3.zero;
            if (floor == 1)
                { pos = new Vector3(Random.Range(-2f, 0f), y, 0f); }
            else if (floor == 2)
               { pos = new Vector3(Random.Range(-2f, 1f), y, 0f); }
            else if (floor == 3)
                { pos = new Vector3(Random.Range(0f, 3f), y, 0f); }

            ObjectSpawn plat = new ObjectSpawn("PlatformMedium", pos);
            queue.Add(plat);
            float minX = pos.x - 2.1f;
            float maxX = pos.x + 2.1f;

            float value = Random.value;
            if (value < 0.6f)
            {
                ObjectSpawn obj1 = RandomObject(floor, minX, pos.x - 0.4f);
                if (obj1 != null)
                {
                    if (obj1.tag == "Soot")
                    {
                        SpawnSoot(queue, Random.Range(2, 4), minX, ySoot);
                    }
                    else
                    {
                        queue.Add(obj1);
                    }
                }

                ObjectSpawn obj2 = RandomObject(floor, pos.x + 0.4f, maxX);
                if (obj2 != null)
                {
                    if (obj2.tag == "Soot")
                    {
                        SpawnSoot(queue, Random.Range(2, 4), pos.x + 0.4f, ySoot);
                    }
                    else
                    {
                        queue.Add(obj2);
                    }
                }
            }
            else if (value >= 0.6f)
            {
                ObjectSpawn obj = RandomObject(floor, minX, maxX);
                if (obj != null)
                {
                    if (obj.tag == "Soot")
                    {
                        SpawnSoot(queue, Random.Range(2, 8), minX, ySoot);
                    }
                    else
                    {
                        queue.Add(obj);
                    }
                }
            }
        }
        else if (typeplatform == "long")
        {
            Vector3 pos = Vector3.zero;
            if (floor == 1)
                pos = new Vector3(Random.Range(-2f, 1f), y, 0f);
            else if (floor == 2)
                pos = new Vector3(Random.Range(-1f, 1f), y, 0f);
            else if (floor == 3)
                pos = new Vector3(Random.Range(0f, 2f), y, 0f);

            ObjectSpawn plat = new ObjectSpawn("PlatformLong", pos);
            queue.Add(plat);
            float value = Random.value;
            if (value < 0.6f) // 60% ra 2 doi tuong
            {
                ObjectSpawn obj1 = RandomObject(floor, plat.pos.x - 4f, plat.pos.x - 1f);
                if (obj1 != null)
                {
                    if (obj1.tag == "Soot")
                    {
                        SpawnSoot(queue, Random.Range(2, 6), plat.pos.x - 4f, ySoot);
                    }
                    else
                        queue.Add(obj1);
                }

                ObjectSpawn obj2 = RandomObject(floor, plat.pos.x + 1f, pos.x + 4f);
                if (obj2 != null)
                {
                    if (obj2.tag == "Soot")
                    {
                        SpawnSoot(queue, Random.Range(2, 6), plat.pos.x + 0.5f, ySoot);
                    }
                    else
                        queue.Add(obj2);
                }
            }
            else if (value >= 0.6f) // 40% ra 1 doi tuong
            {
                ObjectSpawn obj = RandomObject(floor, plat.pos.x - 2f, plat.pos.x + 2f);
                if (obj != null)
                {
                    if (obj.tag == "Soot")
                    {
                        SpawnSoot(queue, Random.Range(2, 8), plat.pos.x - 2.1f, ySoot);
                    }
                    else
                        queue.Add(obj);
                }

            }
        }
    }

    private string GetRandomPlatformType()//V
    {
        int rand = Random.Range(1, 4);
        switch (rand)
        {
            case 1: return "short";
            case 2: return "medium";
            case 3: return "long";
            default: return null;
        }
    }
     float GetFloorYPosition(int floor)
    {
        // Kiểm tra floor có hợp lệ không (1 <= floor <= 3)
        if (floor >= 1 && floor <= PLATFORM_Y.Length)
        {
            return PLATFORM_Y[floor - 1]; // Vì mảng bắt đầu từ index 0
        }

        // Trả về giá trị mặc định nếu floor không hợp lệ
        return float.MinValue; // Hoặc throw new ArgumentException("Invalid floor");
    }
    private float GetSootYPosition(int floor)
    {
        // Sử dụng hệ thống mảng constant đã khai báo
        if (floor >= 0 && floor < SOOT_Y.Length)
        {
            return SOOT_Y[floor];
        }

        // Fallback logic thông minh:
        return floor switch
        {
            < 0 => GROUND_Y + 0.5f,    // Nếu floor âm
            _ => PLATFORM_Y[^1] + 0.7f  // Nếu floor vượt quá: lấy Y cao nhất + offset
        };
    }

    void SpawnSoot(List<ObjectSpawn> queue, int amount, float xFirst, float y)//V
    {
        for (int i = 0; i < amount; i++)
        {
            ObjectSpawn soot = new ObjectSpawn("Soot", new Vector3((float)(i * 0.6f) + xFirst, y, 0f));
            queue.Add(soot);
        }
    }
    private ObjectSpawn RandomObject(int floor, float minX, float maxX)
    {
        // 1. Validate input
        if (floor < 0) floor = 0;

        // 2. Tính toán vị trí X và Y cơ bản
        float xPos = Random.Range(minX, maxX);
        float yPos = GetSootYPosition(floor); // Sử dụng hàm đã tối ưu

        // 3. Hệ thống xác suất nhiều lớp (Layered Probability)
        float randValue = Random.value;

        // 4. Phân phối xác suất (Có thể điều chỉnh dễ dàng)
        return randValue switch
        {
            < 0.15f => RandomEnemy(xPos, floor),    // 15% enemy
            < 0.30f => new ObjectSpawn("Stone", new Vector3(xPos, GetEnemyYPos(floor), 0)), // 15% stone
            < 0.8f => GenerateSootCluster(xPos, yPos, floor), // 50% soot cluster
            < 0.95f => null,                        // 15% empty
            _ => RandomItem(xPos, floor)      // 5% item
        };
    }

    // Hàm hỗ trợ tạo cụm soot
    private ObjectSpawn GenerateSootCluster(float xPos, float yPos, int floor)
    {
        // Tạo 1 soot chính và sẽ spawn thêm các soot khác ở hàm khác
        return new ObjectSpawn("Soot", new Vector3(xPos, yPos, 0));
    }
    void SpawnObjectInGroundEmpty(List<ObjectSpawn> queue, float minX, float maxX)
    {
        // 1. Tối ưu hóa random floor selection
        bool spawnGroundFloor = Random.value < 0.6f; // 60% ở tầng 0, 40% tầng 1

        if (spawnGroundFloor)
        {
            // 2. Sử dụng RandomObject tối ưu
            ObjectSpawn obj = RandomObject(0, minX, maxX);

            if (obj != null)
            {
                // 3. Xử lý soot cluster hiệu quả hơn
                if (obj.tag == "Soot")
                {
                    SpawnSoot(queue,
                        Random.Range(2, 5),
                        Random.Range(minX, maxX), // Random x position trong khoảng
                        GetSootYPosition(0));
                }
                else
                {
                    queue.Add(obj);
                }
            }
        }
        else // Tầng 1 (platform)
        {
            // 4. Tối ưu tỷ lệ spawn item/soot
            float rand = Random.value;

            if (rand < 0.05f) // 5% item
            {
                float xPos = Random.Range(minX, maxX);
                ObjectSpawn item = RandomItem(xPos, 1); // Sử dụng phiên bản tối ưu
                if (item != null)
                {
                    queue.Add(item);
                }
            }
            else if (rand < 0.8f) // 80%soot
            {
                SpawnSoot(queue,
                    Random.Range(2, 6), // Tăng đa dạng số lượng
                    Random.Range(minX, maxX),
                    GetSootYPosition(1));
            }
            // 15% trống (không spawn gì)
        }
    }
    void GenerateGroundWater(List<ObjectSpawn> objects, bool waterOnleft)//
    {
        float baseX = waterOnleft ? -1f : 1f;
        float posbaseX = baseX * 4.5f;
        int rand_numberofFloor = Random.Range(1, 3);
        switch (rand_numberofFloor)
        {
            case 1:
                {
                    string rand_typePlatform = GetRandomPlatformType();
                    bool isSpawnObject = Random.value < 0.6f;
                    switch (rand_typePlatform)
                    {
                        case "short":
                            {

                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(Random.Range(posbaseX - 4.5f, posbaseX - 3.5f), GetFloorYPosition(1), 0), isSpawnObject);
                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(Random.Range(posbaseX + 0.5f, posbaseX + 1.5f), GetFloorYPosition(1), 0), isSpawnObject);
                                break;
                            }
                        case "medium":
                            {
                                SpawnPlatformAnyWhere(objects, 1, "medium", new Vector3(Random.Range(posbaseX - 2.5f, posbaseX - 0.5f), GetFloorYPosition(1), 0), isSpawnObject);
                                break;
                            }
                        case "long":
                            {
                                SpawnPlatformAnyWhere(objects, 1, "long", new Vector3(Random.Range(posbaseX - 1.5f, posbaseX + 0.5f), GetFloorYPosition(1), 0), isSpawnObject);
                                break;
                            }
                        default: break;
                    }
                    break;
                }
            case 2:
                {
                    string typePlatform = GetRandomPlatformType();
                    bool isSpawnObject = Random.value < 0.6f;
                    switch (typePlatform)
                    {
                        case "short":
                            {

                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(Random.Range(posbaseX - 4.5f, posbaseX - 3.5f), GetFloorYPosition(1), 0), isSpawnObject);
                                SpawnPlatformAnyWhere(objects, 1, "short", new Vector3(Random.Range(posbaseX + 0.5f, posbaseX + 1.5f), GetFloorYPosition(1), 0), isSpawnObject);
                                break;
                            }
                        case "medium":
                            {

                                SpawnPlatformAnyWhere(objects, 1, "medium", new Vector3(Random.Range(posbaseX - 2.5f, posbaseX - 0.5f), GetFloorYPosition(1), 0), isSpawnObject);
                                break;
                            }

                        case "long":
                            {

                                SpawnPlatformAnyWhere(objects, 1, "long", new Vector3(Random.Range(posbaseX - 1.5f, posbaseX + 0.5f), GetFloorYPosition(1), 0), isSpawnObject);
                                break;
                            }

                    }

                    string typePlatform2 = GetRandomPlatformType();
                    bool isSpawnObject2 = Random.value < 0.4f;
                    switch (typePlatform2)
                    {
                        case "short":
                            {
                                SpawnPlatformAnyWhere(objects, 2, "short", new Vector3(Random.Range(posbaseX - 0.5f, posbaseX + 1.5f), GetFloorYPosition(2), 0), isSpawnObject2);
                                break;
                            }
                        case "medium":
                            {
                                SpawnPlatformAnyWhere(objects, 2, "medium", new Vector3(Random.Range(posbaseX, posbaseX + 3.5f), GetFloorYPosition(2), 0), isSpawnObject2);
                                break;
                            }
                        case "long":
                            {
                                SpawnPlatformAnyWhere(objects, 2, "long", new Vector3(Random.Range(posbaseX + 0.5f, posbaseX + 4.5f), GetFloorYPosition(2), 0), isSpawnObject2);
                                break;
                            }
                    }
                    break;

                }
            default:
                { break; }

        }



    }
    void SpawnPlatformAnyWhere(List<ObjectSpawn> queue, int floor, string typePlatform, Vector3 pos, bool isObjectOnPlatform)//V
    {
        float posYSoot = GetSootYPosition(floor);
        switch (typePlatform)
        {

            case "short":
                {
                    ObjectSpawn plat = new ObjectSpawn("PlatformShort", pos);
                    queue.Add(plat);
                    if (isObjectOnPlatform)
                    {
                        ObjectSpawn obj = RandomObject(floor, pos.x - 1f, pos.x + 1f);
                        if (obj != null)
                        {
                            if (obj.tag == "Soot")
                            {
                                SpawnSoot(queue, Random.Range(2, 5), pos.x - 1.5f, posYSoot);
                            }
                            else
                            {
                                queue.Add(obj);
                            }
                        }
                    }
                    break;
                }
            case "medium":
                {
                    ObjectSpawn plat = new ObjectSpawn("PlatformMedium", pos);
                    queue.Add(plat);
                    if (isObjectOnPlatform)
                    {
                        ObjectSpawn obj = RandomObject(floor, pos.x - 2f, pos.x + 2f);
                        if (obj != null)
                        {
                            if (obj.tag == "Soot")
                            {
                                SpawnSoot(queue, Random.Range(3, 8), pos.x - 1.9f, posYSoot);
                            }
                            else
                            {
                                queue.Add(obj);
                            }
                        }
                    }
                    break;
                }
            case "long":
                {
                    ObjectSpawn plat = new ObjectSpawn("PlatformLong", pos);
                    queue.Add(plat);
                    if (isObjectOnPlatform)
                    {
                        int rand_amount = Random.Range(1, 3);
                        if (rand_amount == 1)
                        {
                            ObjectSpawn obj = RandomObject(floor, pos.x - 3f, pos.x + 3f);
                            if (obj != null)
                            {
                                if (obj.tag == "Soot")
                                {
                                    SpawnSoot(queue, Random.Range(3, 10), pos.x - 3f, posYSoot);
                                }
                                else
                                {
                                    queue.Add(obj);
                                }
                            }
                        }
                        else if (rand_amount == 2)
                        {
                            ObjectSpawn obj1 = RandomObject(floor, pos.x - 3f, pos.x - 0.6f);
                            if (obj1 != null)
                            {
                                if (obj1.tag == "Soot")
                                {
                                    SpawnSoot(queue, Random.Range(2, 6), pos.x - 4f, posYSoot);
                                }
                                else
                                {
                                    queue.Add(obj1);
                                }
                            }

                            ObjectSpawn obj2 = RandomObject(floor, pos.x + 0.4f, pos.x + 3f);
                            if (obj2 != null)
                            {
                                if (obj2.tag == "Soot")
                                {
                                    SpawnSoot(queue, Random.Range(3, 7), pos.x + 0.4f, posYSoot);
                                }
                                else
                                {
                                    queue.Add(obj2);
                                }
                            }
                        }

                    }
                    break;
                }
            default:
                break;
        }
    }
} 
