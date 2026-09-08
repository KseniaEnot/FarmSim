using Zenject;
using UnityEngine;

public class GameInstaller : MonoInstaller
{


    public override void InstallBindings()
    {
        Container.Bind<IInventory>().FromInstance(GetComponent<Obj_Inventory>()).AsSingle();
        Container.Bind<IGeterPlayerInfo>().FromComponentInHierarchy().AsSingle();  // todo: need an entry point that will set the player in the scene from the prefab
    }
}
