extern "C" void RegisterStaticallyLinkedModulesGranular()
{
	void RegisterModule_SharedInternals();
	RegisterModule_SharedInternals();

	void RegisterModule_Core();
	RegisterModule_Core();

	void RegisterModule_Animation();
	RegisterModule_Animation();

	void RegisterModule_GraphicsStateCollectionSerializer();
	RegisterModule_GraphicsStateCollectionSerializer();

	void RegisterModule_HierarchyCore();
	RegisterModule_HierarchyCore();

	void RegisterModule_InputLegacy();
	RegisterModule_InputLegacy();

	void RegisterModule_IMGUI();
	RegisterModule_IMGUI();

	void RegisterModule_InputForUI();
	RegisterModule_InputForUI();

	void RegisterModule_JSONSerialize();
	RegisterModule_JSONSerialize();

	void RegisterModule_Physics();
	RegisterModule_Physics();

	void RegisterModule_Properties();
	RegisterModule_Properties();

	void RegisterModule_RuntimeInitializeOnLoadManagerInitializer();
	RegisterModule_RuntimeInitializeOnLoadManagerInitializer();

	void RegisterModule_TextRendering();
	RegisterModule_TextRendering();

	void RegisterModule_TextCoreFontEngine();
	RegisterModule_TextCoreFontEngine();

	void RegisterModule_TextCoreTextEngine();
	RegisterModule_TextCoreTextEngine();

	void RegisterModule_UI();
	RegisterModule_UI();

	void RegisterModule_UIElements();
	RegisterModule_UIElements();

	void RegisterModule_WebGL();
	RegisterModule_WebGL();

}

template <typename T> void RegisterUnityClass(const char*);
template <typename T> void RegisterStrippedType(int, const char*, const char*);

void InvokeRegisterStaticallyLinkedModuleClasses()
{
	// Do nothing (we're in stripping mode)
}

class Animator; template <> void RegisterUnityClass<Animator>(const char*);
class AnimatorController; template <> void RegisterUnityClass<AnimatorController>(const char*);
class AnimatorOverrideController; template <> void RegisterUnityClass<AnimatorOverrideController>(const char*);
class RuntimeAnimatorController; template <> void RegisterUnityClass<RuntimeAnimatorController>(const char*);
class Behaviour; template <> void RegisterUnityClass<Behaviour>(const char*);
class BuildSettings; template <> void RegisterUnityClass<BuildSettings>(const char*);
class Camera; template <> void RegisterUnityClass<Camera>(const char*);
namespace Unity { class Component; } template <> void RegisterUnityClass<Unity::Component>(const char*);
class ComputeShader; template <> void RegisterUnityClass<ComputeShader>(const char*);
class Cubemap; template <> void RegisterUnityClass<Cubemap>(const char*);
class CubemapArray; template <> void RegisterUnityClass<CubemapArray>(const char*);
class DelayedCallManager; template <> void RegisterUnityClass<DelayedCallManager>(const char*);
class EditorExtension; template <> void RegisterUnityClass<EditorExtension>(const char*);
class GameManager; template <> void RegisterUnityClass<GameManager>(const char*);
class GameObject; template <> void RegisterUnityClass<GameObject>(const char*);
class GlobalGameManager; template <> void RegisterUnityClass<GlobalGameManager>(const char*);
class GraphicsSettings; template <> void RegisterUnityClass<GraphicsSettings>(const char*);
class InputManager; template <> void RegisterUnityClass<InputManager>(const char*);
class LevelGameManager; template <> void RegisterUnityClass<LevelGameManager>(const char*);
class Light; template <> void RegisterUnityClass<Light>(const char*);
class LightProbes; template <> void RegisterUnityClass<LightProbes>(const char*);
class LightingSettings; template <> void RegisterUnityClass<LightingSettings>(const char*);
class LightmapSettings; template <> void RegisterUnityClass<LightmapSettings>(const char*);
class LowerResBlitTexture; template <> void RegisterUnityClass<LowerResBlitTexture>(const char*);
class Material; template <> void RegisterUnityClass<Material>(const char*);
class Mesh; template <> void RegisterUnityClass<Mesh>(const char*);
class MeshFilter; template <> void RegisterUnityClass<MeshFilter>(const char*);
class MeshRenderer; template <> void RegisterUnityClass<MeshRenderer>(const char*);
class MonoBehaviour; template <> void RegisterUnityClass<MonoBehaviour>(const char*);
class MonoManager; template <> void RegisterUnityClass<MonoManager>(const char*);
class MonoScript; template <> void RegisterUnityClass<MonoScript>(const char*);
class NamedObject; template <> void RegisterUnityClass<NamedObject>(const char*);
class Object; template <> void RegisterUnityClass<Object>(const char*);
class PlayerSettings; template <> void RegisterUnityClass<PlayerSettings>(const char*);
class PreloadData; template <> void RegisterUnityClass<PreloadData>(const char*);
class QualitySettings; template <> void RegisterUnityClass<QualitySettings>(const char*);
namespace UI { class RectTransform; } template <> void RegisterUnityClass<UI::RectTransform>(const char*);
class ReflectionProbe; template <> void RegisterUnityClass<ReflectionProbe>(const char*);
class RenderSettings; template <> void RegisterUnityClass<RenderSettings>(const char*);
class RenderTexture; template <> void RegisterUnityClass<RenderTexture>(const char*);
class Renderer; template <> void RegisterUnityClass<Renderer>(const char*);
class ResourceManager; template <> void RegisterUnityClass<ResourceManager>(const char*);
class RuntimeInitializeOnLoadManager; template <> void RegisterUnityClass<RuntimeInitializeOnLoadManager>(const char*);
class Shader; template <> void RegisterUnityClass<Shader>(const char*);
class ShaderNameRegistry; template <> void RegisterUnityClass<ShaderNameRegistry>(const char*);
class SortingGroup; template <> void RegisterUnityClass<SortingGroup>(const char*);
class Sprite; template <> void RegisterUnityClass<Sprite>(const char*);
class SpriteAtlas; template <> void RegisterUnityClass<SpriteAtlas>(const char*);
class SpriteRenderer; template <> void RegisterUnityClass<SpriteRenderer>(const char*);
class TagManager; template <> void RegisterUnityClass<TagManager>(const char*);
class TextAsset; template <> void RegisterUnityClass<TextAsset>(const char*);
class Texture; template <> void RegisterUnityClass<Texture>(const char*);
class Texture2D; template <> void RegisterUnityClass<Texture2D>(const char*);
class Texture2DArray; template <> void RegisterUnityClass<Texture2DArray>(const char*);
class Texture3D; template <> void RegisterUnityClass<Texture3D>(const char*);
class TimeManager; template <> void RegisterUnityClass<TimeManager>(const char*);
class Transform; template <> void RegisterUnityClass<Transform>(const char*);
class BoxCollider; template <> void RegisterUnityClass<BoxCollider>(const char*);
class CapsuleCollider; template <> void RegisterUnityClass<CapsuleCollider>(const char*);
class Collider; template <> void RegisterUnityClass<Collider>(const char*);
class MeshCollider; template <> void RegisterUnityClass<MeshCollider>(const char*);
class PhysicsManager; template <> void RegisterUnityClass<PhysicsManager>(const char*);
class SphereCollider; template <> void RegisterUnityClass<SphereCollider>(const char*);
namespace TextRendering { class Font; } template <> void RegisterUnityClass<TextRendering::Font>(const char*);
namespace UI { class Canvas; } template <> void RegisterUnityClass<UI::Canvas>(const char*);
namespace UI { class CanvasGroup; } template <> void RegisterUnityClass<UI::CanvasGroup>(const char*);
namespace UI { class CanvasRenderer; } template <> void RegisterUnityClass<UI::CanvasRenderer>(const char*);
class UIRenderer; template <> void RegisterUnityClass<UIRenderer>(const char*);

void RegisterAllClasses()
{
void RegisterBuiltinTypes();
RegisterBuiltinTypes();
	//Total: 68 non stripped classes
	//0. Animator
	RegisterUnityClass<Animator>("Animation");
	//1. AnimatorController
	RegisterUnityClass<AnimatorController>("Animation");
	//2. AnimatorOverrideController
	RegisterUnityClass<AnimatorOverrideController>("Animation");
	//3. RuntimeAnimatorController
	RegisterUnityClass<RuntimeAnimatorController>("Animation");
	//4. Behaviour
	RegisterUnityClass<Behaviour>("Core");
	//5. BuildSettings
	RegisterUnityClass<BuildSettings>("Core");
	//6. Camera
	RegisterUnityClass<Camera>("Core");
	//7. Component
	RegisterUnityClass<Unity::Component>("Core");
	//8. ComputeShader
	RegisterUnityClass<ComputeShader>("Core");
	//9. Cubemap
	RegisterUnityClass<Cubemap>("Core");
	//10. CubemapArray
	RegisterUnityClass<CubemapArray>("Core");
	//11. DelayedCallManager
	RegisterUnityClass<DelayedCallManager>("Core");
	//12. EditorExtension
	RegisterUnityClass<EditorExtension>("Core");
	//13. GameManager
	RegisterUnityClass<GameManager>("Core");
	//14. GameObject
	RegisterUnityClass<GameObject>("Core");
	//15. GlobalGameManager
	RegisterUnityClass<GlobalGameManager>("Core");
	//16. GraphicsSettings
	RegisterUnityClass<GraphicsSettings>("Core");
	//17. InputManager
	RegisterUnityClass<InputManager>("Core");
	//18. LevelGameManager
	RegisterUnityClass<LevelGameManager>("Core");
	//19. Light
	RegisterUnityClass<Light>("Core");
	//20. LightProbes
	RegisterUnityClass<LightProbes>("Core");
	//21. LightingSettings
	RegisterUnityClass<LightingSettings>("Core");
	//22. LightmapSettings
	RegisterUnityClass<LightmapSettings>("Core");
	//23. LowerResBlitTexture
	RegisterUnityClass<LowerResBlitTexture>("Core");
	//24. Material
	RegisterUnityClass<Material>("Core");
	//25. Mesh
	RegisterUnityClass<Mesh>("Core");
	//26. MeshFilter
	RegisterUnityClass<MeshFilter>("Core");
	//27. MeshRenderer
	RegisterUnityClass<MeshRenderer>("Core");
	//28. MonoBehaviour
	RegisterUnityClass<MonoBehaviour>("Core");
	//29. MonoManager
	RegisterUnityClass<MonoManager>("Core");
	//30. MonoScript
	RegisterUnityClass<MonoScript>("Core");
	//31. NamedObject
	RegisterUnityClass<NamedObject>("Core");
	//32. Object
	//Skipping Object
	//33. PlayerSettings
	RegisterUnityClass<PlayerSettings>("Core");
	//34. PreloadData
	RegisterUnityClass<PreloadData>("Core");
	//35. QualitySettings
	RegisterUnityClass<QualitySettings>("Core");
	//36. RectTransform
	RegisterUnityClass<UI::RectTransform>("Core");
	//37. ReflectionProbe
	RegisterUnityClass<ReflectionProbe>("Core");
	//38. RenderSettings
	RegisterUnityClass<RenderSettings>("Core");
	//39. RenderTexture
	RegisterUnityClass<RenderTexture>("Core");
	//40. Renderer
	RegisterUnityClass<Renderer>("Core");
	//41. ResourceManager
	RegisterUnityClass<ResourceManager>("Core");
	//42. RuntimeInitializeOnLoadManager
	RegisterUnityClass<RuntimeInitializeOnLoadManager>("Core");
	//43. Shader
	RegisterUnityClass<Shader>("Core");
	//44. ShaderNameRegistry
	RegisterUnityClass<ShaderNameRegistry>("Core");
	//45. SortingGroup
	RegisterUnityClass<SortingGroup>("Core");
	//46. Sprite
	RegisterUnityClass<Sprite>("Core");
	//47. SpriteAtlas
	RegisterUnityClass<SpriteAtlas>("Core");
	//48. SpriteRenderer
	RegisterUnityClass<SpriteRenderer>("Core");
	//49. TagManager
	RegisterUnityClass<TagManager>("Core");
	//50. TextAsset
	RegisterUnityClass<TextAsset>("Core");
	//51. Texture
	RegisterUnityClass<Texture>("Core");
	//52. Texture2D
	RegisterUnityClass<Texture2D>("Core");
	//53. Texture2DArray
	RegisterUnityClass<Texture2DArray>("Core");
	//54. Texture3D
	RegisterUnityClass<Texture3D>("Core");
	//55. TimeManager
	RegisterUnityClass<TimeManager>("Core");
	//56. Transform
	RegisterUnityClass<Transform>("Core");
	//57. BoxCollider
	RegisterUnityClass<BoxCollider>("Physics");
	//58. CapsuleCollider
	RegisterUnityClass<CapsuleCollider>("Physics");
	//59. Collider
	RegisterUnityClass<Collider>("Physics");
	//60. MeshCollider
	RegisterUnityClass<MeshCollider>("Physics");
	//61. PhysicsManager
	RegisterUnityClass<PhysicsManager>("Physics");
	//62. SphereCollider
	RegisterUnityClass<SphereCollider>("Physics");
	//63. Font
	RegisterUnityClass<TextRendering::Font>("TextRendering");
	//64. Canvas
	RegisterUnityClass<UI::Canvas>("UI");
	//65. CanvasGroup
	RegisterUnityClass<UI::CanvasGroup>("UI");
	//66. CanvasRenderer
	RegisterUnityClass<UI::CanvasRenderer>("UI");
	//67. UIRenderer
	RegisterUnityClass<UIRenderer>("UIElements");

}
