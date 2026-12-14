using Zenject;

public sealed class SignalInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        SignalBusInstaller.Install(Container);
        DeclareSignals();
    }
    
    private void DeclareSignals()
    {
        Container.DeclareSignal<ShipDeadSignal>();
        
        Container.DeclareSignal<EnemyDefeatedSignal>();
        Container.DeclareSignal<PauseStateChangedSignal>(); //
        Container.DeclareSignal<PauseStateChanged>();
        Container.DeclareSignal<RocketFiredSignal>();
        Container.DeclareSignal<ScoreChangedSignal>();
        // Container.DeclareSignal<ShipSpeedChangedSignal>();
        Container.DeclareSignal<ShipTakeDamagedSignal>();
        Container.DeclareSignal<LaserFiredSignal>();
        
        Container.DeclareSignal<CreatedSignal<BigAsteroid>>();
        Container.DeclareSignal<CreatedSignal<Rocket>>();
        Container.DeclareSignal<CreatedSignal<Ship>>();//??
        Container.DeclareSignal<CreatedSignal<SmallAsteroid>>();
        Container.DeclareSignal<CreatedSignal<Ufo>>();
        Container.DeclareSignal<CreatedSignal<Laser>>();
        
        Container.DeclareSignal<ReleaseSignal<BigAsteroid>>();
        Container.DeclareSignal<ReleaseSignal<Rocket>>();
        Container.DeclareSignal<ReleaseSignal<Ship>>();//??
        Container.DeclareSignal<ReleaseSignal<SmallAsteroid>>();
        Container.DeclareSignal<ReleaseSignal<Ufo>>();
        Container.DeclareSignal<ReleaseSignal<Laser>>();
        
        Container.DeclareSignal<BodyCollisionSignal>();
        
        Container.DeclareSignal<LoadSignal>();
        Container.DeclareSignal<SaveSignal>();
    }
}