using UnityEngine;
#if ENABLE_INPUT_SYSTEM && FURNITURE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace AssetSmithy.LowPolyFurniture
{
    /// <summary>
    /// Demo helper for the demo scenes (not needed in your game): in Play Mode, click a door, drawer or lid to open or close
    /// just that part, click the body of a piece of furniture to open or close all its parts, press Space to open or close
    /// everything. It only sets Animator bools, the same way your own scripts can: every movable part has its own bool
    /// "Open_&lt;Part&gt;" (for example "Open_Drawer_2"), and the bool "Open" opens all parts of a prop at once.
    /// Works with the Input Manager and with the Input System package.
    /// "Animation Speed" sets the Animator float "Speed" of every prop (1 = one second per open or close).
    /// </summary>
    public class FurnitureAnimationDemo : MonoBehaviour
    {
        [Tooltip("Shows the controls in the top left corner. Switch it off for recordings.")]
        public bool showHint = true;

        [Tooltip("Speed of the open and close animations: 1 = one second, 2 = twice as fast. Can be changed while playing.")]
        [Range(0.1f, 5f)] public float animationSpeed = 1f;

        const string Hint = "Click a door, drawer or lid to open / close it   -   Click the body: whole piece   -   Space: open / close all";
        static readonly int SpeedParameter = Animator.StringToHash("Speed");
        Animator[] animators;
        float appliedSpeed = -1f;
        GUIStyle hintStyle;

        Animator[] Animators => animators ??= GetComponentsInChildren<Animator>();

        void Update()
        {
            if (!Mathf.Approximately(appliedSpeed, animationSpeed)) SetAnimationSpeed(animationSpeed);
            if (ClickPressed()) HandleClick(PointerPosition());
            if (SpacePressed()) ToggleAll();
        }

        /// <summary>Opens or closes the part under the given screen position (or all parts of the prop when its body was hit)
        /// and returns its Animator (null if nothing movable was hit).</summary>
        public Animator HandleClick(Vector2 screenPosition)
        {
            var cam = Camera.main;
            if (cam == null || !Physics.Raycast(cam.ScreenPointToRay(screenPosition), out var hit, 1000f)) return null;
            var animator = hit.collider.GetComponentInParent<Animator>();
            if (animator == null) return null;
            var part = PartParameter(animator, hit.collider.transform);
            if (part != null) animator.SetBool(part, !animator.GetBool(part));
            else SetAllParts(animator, !AllPartsOpen(animator));
            return animator;
        }

        /// <summary>Name of the bool "Open_&lt;Part&gt;" of the movable part that holds the given transform, or null.</summary>
        public static string PartParameter(Animator animator, Transform t)
        {
            for (; t != null && t != animator.transform; t = t.parent)
                foreach (var p in animator.parameters)
                    if (p.type == AnimatorControllerParameterType.Bool && p.name.StartsWith("Open_"))
                    {
                        var part = p.name.Substring(5);
                        if (t.name == part || t.name.EndsWith("_" + part)) return p.name;
                    }
            return null;
        }

        /// <summary>True when every part of the prop is open.</summary>
        public static bool AllPartsOpen(Animator animator)
        {
            foreach (var p in animator.parameters)
                if (p.type == AnimatorControllerParameterType.Bool && p.name.StartsWith("Open_") && !animator.GetBool(p.name)) return false;
            return true;
        }

        /// <summary>Opens or closes every part of the prop one by one (each part keeps its own bool).</summary>
        public static void SetAllParts(Animator animator, bool open)
        {
            foreach (var p in animator.parameters)
                if (p.type == AnimatorControllerParameterType.Bool && p.name.StartsWith("Open_")) animator.SetBool(p.name, open);
        }

        /// <summary>Sets the open and close speed of every prop (1 = one second).</summary>
        public void SetAnimationSpeed(float speed)
        {
            animationSpeed = speed;
            appliedSpeed = speed;
            foreach (var a in Animators) a.SetFloat(SpeedParameter, speed);
        }

        /// <summary>Opens all parts of all props, or closes them when everything is already open.</summary>
        public void ToggleAll()
        {
            bool allOpen = true;
            foreach (var a in Animators) allOpen &= AllPartsOpen(a);
            foreach (var a in Animators) SetAllParts(a, !allOpen);
        }

        void OnGUI()
        {
            if (!showHint) return;
            hintStyle ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleLeft, padding = new RectOffset(12, 12, 6, 6) };
            hintStyle.fontSize = Mathf.Max(14, Screen.height / 45);
            var content = new GUIContent(Hint);
            var size = hintStyle.CalcSize(content);
            GUI.Box(new Rect(16, 16, size.x, size.y), content, hintStyle);
        }

#if ENABLE_INPUT_SYSTEM && FURNITURE_INPUT_SYSTEM
        static bool ClickPressed() => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        static Vector2 PointerPosition() => Mouse.current.position.ReadValue();
        static bool SpacePressed() => Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        static bool ClickPressed() => Input.GetMouseButtonDown(0);
        static Vector2 PointerPosition() => Input.mousePosition;
        static bool SpacePressed() => Input.GetKeyDown(KeyCode.Space);
#else
        // "Active Input Handling" is set to the Input System, but its package is not installed: no mouse or keyboard to read
        void Start() => Debug.Log("Low Poly Furniture demo: install the package \"Input System\" in the Package Manager to click the props.");
        static bool ClickPressed() => false;
        static Vector2 PointerPosition() => Vector2.zero;
        static bool SpacePressed() => false;
#endif
    }
}
