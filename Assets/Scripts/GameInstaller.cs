using FarmSim.Farming;
using FarmSim.Inventory;
using FarmSim.Player;
using Zenject;
using UnityEngine;

namespace FarmSim
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField, Min(1)] private float _secondsPerDay = 120f;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<GameClock>().AsSingle().WithArguments(_secondsPerDay);
            Container.Bind<IInventory>().FromInstance(GetComponent<InventoryController>()).AsSingle();
            Container.Bind<PlayerController>().FromComponentInHierarchy().AsSingle();
            Container.Bind<IPlayerInteractionPosition>().FromResolveGetter<PlayerController>(player => player);
            Container.Bind<IPlayerMovement>().FromResolveGetter<PlayerController>(player => player);
            Container.Bind<FarmSystem>().FromComponentInHierarchy().AsSingle();
            Container.Bind<GameInputController>().FromComponentInHierarchy().AsSingle();
        }
    }
}
