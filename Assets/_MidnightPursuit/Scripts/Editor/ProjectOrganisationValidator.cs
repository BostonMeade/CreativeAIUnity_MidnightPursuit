
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MidnightPursuit.Editor
{
    public static class ProjectOrganisationValidator
    {
        private const string Root = "Assets/_MidnightPursuit";

        private static int passed;
        private static int failed;

        [MenuItem("Midnight Pursuit/Validation/Milestone 0.2")]
        public static void Validate()
        {
            passed = 0;
            failed = 0;

            Debug.Log(
                "=== MIDNIGHT PURSUIT: MILESTONE 0.2 ==="
            );

            ValidateFolders();
            ValidateScenes();
            ValidateInputActions();
            ValidateProjectSettings();

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} passed. " +
                $"{failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log("Milestone 0.2 automated validation PASSED.");
            }
            else
            {
                Debug.LogError(
                    "Milestone 0.2 automated validation FAILED."
                );
            }
        }

        private static void ValidateFolders()
        {
            string[] folders =
            {
                "Animations/Characters",
                "Animations/Combat",
                "Art/Characters",
                "Art/Environments",
                "Art/Obstacles",
                "Art/UI",
                "Audio/Music",
                "Audio/SFX",
                "Materials",
                "Prefabs/Characters",
                "Prefabs/Environments",
                "Prefabs/Obstacles",
                "Prefabs/UI",
                "Scenes",
                "Scripts/Core",
                "Scripts/Player",
                "Scripts/QTE",
                "Scripts/Environment",
                "Scripts/Pursuit",
                "Scripts/Combat",
                "Scripts/UI",
                "Scripts/Editor",
                "Settings"
            };

            foreach (string folder in folders)
            {
                Check(
                    AssetDatabase.IsValidFolder($"{Root}/{folder}"),
                    $"Folder exists: {folder}"
                );
            }
        }

        private static void ValidateScenes()
        {
            string menuPath = $"{Root}/Scenes/MainMenu.unity";
            string gameplayPath = $"{Root}/Scenes/Gameplay.unity";

            Check(
                AssetDatabase.LoadAssetAtPath<SceneAsset>(menuPath)
                    != null,
                "MainMenu scene exists"
            );

            Check(
                AssetDatabase.LoadAssetAtPath<SceneAsset>(gameplayPath)
                    != null,
                "Gameplay scene exists"
            );

            EditorBuildSettingsScene[] scenes =
                EditorBuildSettings.scenes;

            bool menuFirst =
                scenes.Length >= 1 &&
                scenes[0].enabled &&
                scenes[0].path == menuPath;

            bool gameplaySecond =
                scenes.Length >= 2 &&
                scenes[1].enabled &&
                scenes[1].path == gameplayPath;

            Check(menuFirst, "MainMenu is first in build scene list");
            Check(gameplaySecond, "Gameplay is second in build scene list");
        }

        private static void ValidateInputActions()
        {
            string inputPath =
                $"{Root}/Settings/MidnightPursuitInput.inputactions";

            InputActionAsset inputAsset =
                AssetDatabase.LoadAssetAtPath<InputActionAsset>(
                    inputPath
                );

            Check(inputAsset != null, "Input Actions asset exists");

            if (inputAsset == null)
            {
                return;
            }

            InputActionMap gameplay =
                inputAsset.FindActionMap("Gameplay");

            Check(gameplay != null, "Gameplay action map exists");

            if (gameplay == null)
            {
                return;
            }

            ValidateAction(gameplay, "QTEUp", "<Keyboard>/upArrow");
            ValidateAction(gameplay, "QTEDown", "<Keyboard>/downArrow");
            ValidateAction(gameplay, "QTELeft", "<Keyboard>/leftArrow");
            ValidateAction(gameplay, "QTERight", "<Keyboard>/rightArrow");
            ValidateAction(gameplay, "Apprehend", "<Keyboard>/space");
            ValidateAction(gameplay, "Pause", "<Keyboard>/escape");
        }

        private static void ValidateAction(
            InputActionMap map,
            string actionName,
            string expectedBinding)
        {
            InputAction action = map.FindAction(actionName);

            bool valid = false;

            if (action != null &&
                action.type == InputActionType.Button)
            {
                foreach (InputBinding binding in action.bindings)
                {
                    if (string.Equals(
                        binding.path,
                        expectedBinding,
                        System.StringComparison.OrdinalIgnoreCase))
                    {
                        valid = true;
                        break;
                    }
                }
            }

            Check(valid, $"Input action configured: {actionName}");
        }

        private static void ValidateProjectSettings()
        {
            Check(
                PlayerSettings.productName == "Midnight Pursuit",
                "Product name configured"
            );

            Check(
                PlayerSettings.bundleVersion == "0.1.0",
                "Initial version configured"
            );

            string projectRoot =
                Path.GetDirectoryName(Application.dataPath);

            Check(
                File.Exists(
                    Path.Combine(projectRoot, "AI_ASSISTANCE_LOG.md")
                ),
                "AI assistance log exists"
            );

            Check(
                File.Exists(
                    Path.Combine(projectRoot, ".gitignore")
                ),
                "Git ignore file exists"
            );
        }

        private static void Check(bool condition, string message)
        {
            if (condition)
            {
                passed++;
                Debug.Log($"[PASS] {message}");
            }
            else
            {
                failed++;
                Debug.LogError($"[FAIL] {message}");
            }
        }
    }
}
