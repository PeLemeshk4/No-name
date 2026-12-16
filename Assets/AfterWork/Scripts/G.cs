using System;
using System.Collections.Generic;
<<<<<<< Updated upstream
using System.IO;
=======
>>>>>>> Stashed changes
using Unity.InferenceEngine;
using UnityEngine;
using UnityEngine.Profiling;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class G : MonoBehaviour
{
    private ModelAsset modelAsset;
    private AIClassifier classifier;

    private CMSEntity playerModel;
    private CMSEntity enemyModel;
    private CMSEntity boxModel;
    private CMSEntity mapModel;
    private CMSEntity currentClassDificultyCoefficient;
    private CMSEntity wariorClassDificultyCoefficient;

    private GameObject playerPfb;
    private GameObject enemyPfb;
    private GameObject boxPfb;
    private GameObject mapPfb;
    private GameObject endRunPfb;

    private ModelAsset modelAsset;
    private AIClassifier classifier;

    private MapGenerator mapGenerator;
    private MapBuilder mapBuilder;
    private MapFloor lowerFloor;
    private MapFloor upperFloor;

    private GameObject player;
    private List<GameObject> enemies;
    private List<GameObject> objects;
    private GameObject endRun;
    private GameObject cam;

    private PlayerActionTracker playerActionTracker;

    private SliderOfController healthPlayerSlider;
    private SliderOfController staminaPlayerSlider;
    private ActionDataUI actionDataUI;

    private void Start()
    {
        LoadData();
        Init();
        StartMainScene();
    }

    private void LoadData()
    {
        CMS.Init();
        playerPfb = Resources.Load<GameObject>("CMS/Prefabs/GameObjects/Player");      
        enemyPfb = Resources.Load<GameObject>("CMS/Prefabs/GameObjects/EnemyTest");       
        boxPfb = Resources.Load<GameObject>("CMS/Prefabs/GameObjects/Map/Box");        
        endRunPfb = Resources.Load<GameObject>("CMS/Prefabs/GameObjects/Map/EndRun");
        modelAsset = Resources.Load<ModelAsset>("Classifier");
    }
    private void Init()
    {
        playerModel = CMS.Get<CMSEntity>("CMS/Prefabs/Models/Entities/PlayerModel");
        enemyModel = CMS.Get<CMSEntity>("CMS/Prefabs/Models/Entities/EnemyTestModel");
        boxModel = CMS.Get<CMSEntity>("CMS/Prefabs/Models/BoxModel");
        mapModel = CMS.Get<CMSEntity>("CMS/Prefabs/Models/MapModel");
<<<<<<< Updated upstream
        currentClassDificultyCoefficient = CMS.Get<CMSEntity>("CMS/Prefabs/Models/ClassDificultyCoefficients/CurrentDificultyCoefficients");
        wariorClassDificultyCoefficient = CMS.Get<CMSEntity>("CMS/Prefabs/Models/ClassDificultyCoefficients/WariorDificultyCoefficientModel");
=======
        modelAsset = Resources.Load<ModelAsset>("Classifier");

        classifier = new AIClassifier(modelAsset);
        classifier.GetClass();
>>>>>>> Stashed changes

        cam = GameObject.FindGameObjectWithTag("MainCamera");
        playerActionTracker = gameObject.AddComponent<PlayerActionTracker>();
        actionDataUI = GameObject.FindGameObjectWithTag("ActionData").GetComponent<ActionDataUI>();
        staminaPlayerSlider = GameObject.FindGameObjectWithTag("StaminaBar").GetComponent<SliderOfController>();
        healthPlayerSlider = GameObject.FindGameObjectWithTag("HealthBar").GetComponent<SliderOfController>();
        classifier = new AIClassifier(modelAsset);
    }

    private void StartMainScene()
    {
        Time.timeScale = 1.0f;
        CreatePlayer();
        CreateMap();
        InitSystems();
        InitUI();
    }
    private void CreatePlayer()
    {
        AddStatesAndVolumes();
        player = Factory.Create(
            playerPfb,
            playerModel);
        player.transform.position = new Vector3(0, 0, 0);
    }
    private void InitSystems()
    {
        playerActionTracker.Init(player.GetComponent<DashAbility>(),
            player.GetComponent<PlayerInitializer>().AttackAbility,
            player.GetComponent<PlayerInitializer>().StateManager);
        playerActionTracker.StartTracking();
        cam.GetComponent<CameraMove>().Init(player.transform);
    }
    private void InitUI()
    {
        staminaPlayerSlider.Init(player.GetComponent<StaminaController>());
        healthPlayerSlider.Init(player.GetComponent<HealthController>());
        actionDataUI.Init(playerActionTracker);
    }

    public void RestartMainScene()
    {
        foreach (List<GameObject> gObjects in new List<List<GameObject>>() { enemies, objects })
        {
            for (int i = gObjects.Count - 1; i >= 0; i--)
            {
                GameObject gObject = gObjects[i];
                gObjects.RemoveAt(i);
                GameObject.Destroy(gObject);
            }
        }
        GameObject.Destroy(endRun);
        mapBuilder.ClearMap();
        playerActionTracker.StopTracking();
        playerActionTracker.ResetData();
        GameObject.Destroy(player);

        StartMainScene();
    }

    private void ResetClassDificulty()
    {
        TagClassDificultyCoeffiecent tagCurrentCDC = currentClassDificultyCoefficient.Get<TagClassDificultyCoeffiecent>();
        tagCurrentCDC.enemies = 1;
        tagCurrentCDC.traps = 1;
        tagCurrentCDC.objects = 1;
    }
    private void UpdateClassDificulty(CMSEntity classDificultyCoefficient)
    {
        TagClassDificultyCoeffiecent tagCurrentCDC = currentClassDificultyCoefficient.Get<TagClassDificultyCoeffiecent>();
        TagClassDificultyCoeffiecent tagCDC = classDificultyCoefficient.Get<TagClassDificultyCoeffiecent>();
        tagCurrentCDC.enemies *= tagCDC.enemies;
        tagCurrentCDC.traps *= tagCDC.traps;
        tagCurrentCDC.objects *= tagCDC.objects;
    }
    private void CreateMap()
    {
        mapBuilder = GameObject.FindGameObjectWithTag("Map").GetComponent<MapBuilder>();
        mapBuilder.Init();

        mapGenerator = new MapGenerator(cam.GetComponent<Camera>(), 0.7f);
        if (lowerFloor == null)
        {
            lowerFloor = mapGenerator.GenerateMapFloor(mapModel, currentClassDificultyCoefficient);
            upperFloor = mapGenerator.GenerateMapFloor(mapModel, puddles: false, enemies: false, boxes: false);
        }
        
        (enemies, objects) = mapBuilder.
            BuildFloor(lowerFloor, true, enemyPfb, enemyModel, boxPfb, boxModel);
        mapBuilder.BuildFloor(upperFloor, false, enemyPfb, enemyModel, boxPfb, boxModel);

        foreach (GameObject enemy in enemies)
        {
            if (enemy.TryGetComponent<EnemyTest>(out EnemyTest enemyTest))
            {
                enemyTest.EnemyDead += playerActionTracker.EnemyDead;
                enemyTest.EnemyDead += EnemyDead;
            }
        }

        foreach (GameObject box in objects)
        {
            if (box.TryGetComponent<Box>(out Box b))
            {
                b.IsDestroyed += playerActionTracker.BoxDestroyed;
                b.IsDestroyed += BoxDestroyed;
            }
        }

        endRun = mapBuilder.BuildEndRun(lowerFloor.Length, endRunPfb, player.transform);
        endRun.GetComponent<EndRun>().RunEnded += RunEnded;
    }

    private void RunEnded(object o, EventArgs e)
    {
        Debug.Log("End");
        Debug.Log(classifier.GetCLass(playerActionTracker.GetData()));
        SaveActionData();
        RestartMainScene();
    }

    private void EnemyDead(object o, EventArgs e)
    {
        enemies.Remove(o as GameObject);
    }

    private void BoxDestroyed(object o, EventArgs e)
    {
        objects.Remove(o as GameObject);
    }

    public void SaveActionData()
    {
        playerActionTracker.SaveData(lowerFloor.EnemiesCount, lowerFloor.BoxesCount);
        playerActionTracker.ResetData();
    }

    // Добавление тэга (словарь не поддерживается в инспекторе этого CMS) 
    private void AddStatesAndVolumes()
    {
        playerModel.Get<TagStatesAndVolumes>().StatesAndVolumes = new Dictionary<States, float>
        {
            { States.Idle, 0 },
            { States.Run, 5 },
            { States.Attack, 7 },
            { States.Jump, 5 },
            { States.Fall, 5 },
            { States.Stealth, 0 },
            { States.StealthRun, 0 }
        };
    }

    private void OnDestroy()
    {
        classifier.Dispose();
    }
}
