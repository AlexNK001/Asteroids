using UnityEngine;
using Zenject;

public sealed class Bootstrap : MonoInstaller
{
    [SerializeField] private Ship _ship;
    [SerializeField] private ShipSpawnPoint _shipSpawnPoint;

    [Header("Prefabs")] 
    [SerializeField] private SmallAsteroid _smallAsteroidPrefab;
    [SerializeField] private BigAsteroid _bigAsteroidPrefab;
    [SerializeField] private Ufo _ufoPrefab;
    [SerializeField] private Rocket _rocketPrefab;
    [SerializeField] private Laser _laserPrefab;

    [Header("Owners Construct")] 
    [SerializeField] private Spawner _spawner;

    [Header("View")] 
    [SerializeField] private ScoreView _scoreView;
    [SerializeField] private ShipSpeedView _shipSpeedView;
    [SerializeField] private UserInputView _userInputView;
    [SerializeField] private UIPauseMenuView _uiPauseMenuView; //
    [SerializeField] private ShipPositionView _shipPositionView;
    [SerializeField] private ShipRotationView _shipRotationView;
    [SerializeField] private LaserChargesView _laserChargesView;
    
    private Data _data;

    public override void InstallBindings()
    {
        BindConfig();
        BindData();

        Container.Bind<Ship>().FromInstance(_ship).AsSingle().NonLazy();
        Container.Bind<ShipSpawnPoint>().FromInstance(_shipSpawnPoint).AsSingle().NonLazy();
        Container.Bind<Spawner>().FromInstance(_spawner).AsSingle().NonLazy();

        BindServices();
        BindPools();

        BindViewModel();
        BindView();

        Container.Bind<CustomScanner>().AsSingle().NonLazy();
        Container.Bind<Resolver>().AsSingle().NonLazy();
    }

    private void BindData()
    {
        var dataReader = new DataSaveLoader();
        _data = dataReader.Read();

        var score = _data.ScoreData ?? new ScoreData(score: 0);
        var ship = _data.ShipData ?? new ShipData(currentHealth: 3, isInvulnerability: false);
        var weapon = _data.WeaponData ?? new WeaponData(isLaserEnabled: false);
        var gameFlow = _data.GameFlowData ?? new GameFlowData(isPlaying: true);
        var velocityData = _data.VelocityData ?? new VelocityData(0f, 1f);
        var bodies = new BodiesData();

        Container.Bind<Data>().FromInstance(_data);

        Container.Bind<ScoreData>().FromInstance(score).AsSingle().NonLazy();
        Container.Bind<ShipData>().FromInstance(ship).AsSingle().NonLazy();
        Container.Bind<WeaponData>().FromInstance(weapon).AsSingle().NonLazy();
        Container.Bind<GameFlowData>().FromInstance(gameFlow).AsSingle().NonLazy();
        Container.Bind<VelocityData>().FromInstance(velocityData).AsSingle().NonLazy();
        Container.Bind<BodiesData>().FromInstance(bodies).AsSingle().NonLazy();
    }

    private void BindViewModel()
    {
        Container.Bind<InputViewModel>().AsSingle().NonLazy();
        Container.Bind<ScoreViewModel>().AsSingle().NonLazy();
        Container.Bind<SpeedViewModel>().AsSingle().NonLazy();
        Container.Bind<ShipMovingViewModel>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<PositionViewModel>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<RotationViewModel>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<LaserChargesViewModel>().AsSingle().NonLazy();
        Container.Bind<ViewModelContainer>().AsSingle().NonLazy();
    }

    private void BindView()
    {
        var container = new ViewContainer
        {
            ScoreView = _scoreView,
            SpeedView = _shipSpeedView,
            UserInputView = _userInputView,
            UIPauseMenuView = _uiPauseMenuView, 
            ShipPositionView = _shipPositionView,
            ShipRotationView = _shipRotationView,
            LaserChargesView = _laserChargesView,
        };

        Container.BindInstance(container);
    }

    [ContextMenu(nameof(WriteDefaultConfig))]
    private void WriteDefaultConfig()
    {
        JsonReader reader = new();
        reader.WriteDefault();
    }

    [ContextMenu(nameof(SaveData))]
    private void SaveData()
    {
        DataSaveLoader saveLoader = new();
        saveLoader.Save(_data);
    }

    [ContextMenu(nameof(SaveShipTransform))]
    private void SaveShipTransform()
    {
        EntityTransformSaveLoader saveLoader = new();
        var sipTransform = new EntityTransformSubData(_ship.transform);
        saveLoader.Save(sipTransform);
    }

    

    private void BindConfig()
    {
        JsonReader reader = new();
        Config config = reader.ReadFromResources();

        Container.BindInstance(config.EnemyConfigs);
        Container.BindInstance(config.InputConfig);
        Container.BindInstance(config.FieldBoundary);
        Container.BindInstance(config.Health);
        Container.BindInstance(config.Price);
        Container.BindInstance(config.Rotation);
        Container.BindInstance(config.Speed);
        Container.BindInstance(config.Weapon);
    }

    private void BindPools()
    {
        var container = new PoolContainer
        {
            BigAsteroidPool = new(_bigAsteroidPrefab, Container),
            SmallAsteroidPool = new(_smallAsteroidPrefab, Container),
            UfoPool = new(_ufoPrefab, Container),
            RocketPool = new(_rocketPrefab, Container),
            LaserPool = new(_laserPrefab, Container),
        };

        Container.BindInstance(container);
    }

    private void BindServices()
    {
        Container.BindInterfacesAndSelfTo<CollisionService>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<HealthService>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<PauseService>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<ScoreService>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<PhysicsService>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<WeaponService>().AsSingle().NonLazy();
        
        Container.BindInterfacesAndSelfTo<SaveService>().AsSingle().NonLazy();
    }
}