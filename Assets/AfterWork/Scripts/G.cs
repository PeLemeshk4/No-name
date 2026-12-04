using System;
using System.Collections.Generic;
using UnityEngine;

public class G : MonoBehaviour
{
    private CMSEntity playerModel;
    private CMSEntity enemyModel;
    private CMSEntity boxModel;
    private CMSEntity mapModel;

    private GameObject playerPfb;
    private GameObject enemyPfb;
    private GameObject boxPfb;

    private MapGenerator mapGenerator;
    private MapBuilder mapBuilder;
    private MapFloor lowerFloor;
    private MapFloor upperFloor;

    private GameObject player;
    private Camera cam;

    private PlayerActionTracker playerActionTracker;

    private SliderOfController healthPlayerSlider;
    private SliderOfController staminaPlayerSlider;
    private ActionDataUI actionData;

    private void Start()
    {
        StartMainScene();
    }

    public void StartMainScene()
    {
        CMS.Init();

        playerPfb = Resources.Load<GameObject>("CMS/Prefabs/GameObjects/Player");
        playerModel = CMS.Get<CMSEntity>("CMS/Prefabs/Models/Entities/PlayerModel");
        enemyPfb = Resources.Load<GameObject>("CMS/Prefabs/GameObjects/EnemyTest");
        enemyModel = CMS.Get<CMSEntity>("CMS/Prefabs/Models/Entities/EnemyTestModel");
        boxPfb = Resources.Load<GameObject>("CMS/Prefabs/GameObjects/Map/Box");
        boxModel = CMS.Get<CMSEntity>("CMS/Prefabs/Models/BoxModel");
        mapModel = CMS.Get<CMSEntity>("CMS/Prefabs/Models/MapModel");

        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();

        AddStatesAndVolumes();
        player = Factory.Create(
            playerPfb,
            playerModel);
        player.transform.position = new Vector3(0, 0, 0);

        playerActionTracker = gameObject.AddComponent<PlayerActionTracker>();
        playerActionTracker.Init(player.GetComponent<DashAbility>(),
            player.GetComponent<PlayerInitializer>().AttackAbility,
            player.GetComponent<PlayerInitializer>().StateManager);
        playerActionTracker.StartTracking();

        staminaPlayerSlider = GameObject.FindGameObjectWithTag("StaminaBar").GetComponent<SliderOfController>();
        staminaPlayerSlider.Init(player.GetComponent<StaminaController>());
        healthPlayerSlider = GameObject.FindGameObjectWithTag("HealthBar").GetComponent<SliderOfController>();
        healthPlayerSlider.Init(player.GetComponent<HealthController>());
        actionData = GameObject.FindGameObjectWithTag("ActionData").GetComponent<ActionDataUI>();
        actionData.Init(playerActionTracker);

        CameraMove camera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CameraMove>();
        camera.Init(player.transform);

        CreateMap(mapModel);

    }

    private void CreateMap(CMSEntity mapModel)
    {
        mapBuilder = GameObject.FindGameObjectWithTag("Map").GetComponent<MapBuilder>();
        mapBuilder.Init();

        mapGenerator = new MapGenerator(playerModel, cam, 0.7f);
        lowerFloor = mapGenerator.GenerateMapFloor(mapModel);
        upperFloor = mapGenerator.GenerateMapFloor(mapModel, puddles:false, enemies:false, boxes:false);

        List<GameObject> enemies;
        List<GameObject> boxes;
        (enemies, boxes) = mapBuilder.BuildFloor(lowerFloor, true, enemyPfb, enemyModel, boxPfb, boxModel);
        mapBuilder.BuildFloor(upperFloor, false, enemyPfb, enemyModel, boxPfb, boxModel);

        foreach (GameObject enemy in enemies)
        {
            if (enemy.TryGetComponent<HealthController>(out HealthController hC))
            {
                hC.HealthIsNull += playerActionTracker.EnemyDead;
            }
        }

        foreach (GameObject box in boxes)
        {
            if (box.TryGetComponent<Box>(out Box b))
            {
                b.IsDestroyed += playerActionTracker.BoxDestroyed;
            }
        }
    }

    public void SaveActionData()
    {
        playerActionTracker.SaveData();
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
}
