using Zenject;
using UnityEngine;

public class GameInstaller : MonoInstaller
{
    [SerializeField, Min(1)] private float _secondsPerDay = 120f;

    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<GameClock>().AsSingle().WithArguments(_secondsPerDay);
        Container.Bind<IInventory>().FromInstance(GetComponent<Obj_Inventory>()).AsSingle();
        Container.Bind<PlayerController>().FromComponentInHierarchy().AsSingle();
        Container.Bind<IGeterPlayerInfo>().FromResolveGetter<PlayerController>(player => player);
        Container.Bind<IMoveable>().FromResolveGetter<PlayerController>(player => player);
        Container.Bind<FarmSystem>().FromComponentInHierarchy().AsSingle();
        Container.Bind<GameInputs>().FromComponentInHierarchy().AsSingle();
    }
}
