using UnityEngine;
using VContainer;
using VContainer.Unity;

/// <summary>
/// Main Dependency Injection container for the game
/// Registers all services, managers, and dependencies
/// 
/// SETUP:
/// 1. Create empty GameObject in scene
/// 2. Add this component
/// 3. Assign references in Inspector
/// </summary>
public class GameLifetimeScope : LifetimeScope
{
    [Header("Configuration")]
    [SerializeField] private GameConfig _config;
    
    [Header("Prefabs")]
    [SerializeField] private Item _itemPrefab;
    
    [Header("Scene References")]
    [SerializeField] private Transform _itemsContainer;
    [SerializeField] private UIManager _uiManager;
    [SerializeField] private PlayerController _playerController;
    
    protected override void Configure(IContainerBuilder builder)
    {
        // Register Configuration
        builder.RegisterInstance(_config);
        
        // Register Prefabs
        builder.RegisterInstance(_itemPrefab);
        builder.RegisterInstance(_itemsContainer);
        
        // Register Services (Singleton pattern)
        builder.Register<ScoreService>(Lifetime.Singleton);
        builder.Register<LevelService>(Lifetime.Singleton);
        builder.Register<ItemSpawner>(Lifetime.Singleton);
        
        // Register VFXPool from scene (if exists)
        builder.RegisterComponentInHierarchy<VFXPool>();
        
        // Register Managers as EntryPoints (auto-initialized)
        builder.RegisterEntryPoint<GameManager>().AsSelf();
        
        // Register MonoBehaviours from scene
        builder.RegisterComponent(_uiManager);
        builder.RegisterComponent(_playerController);
    }
}