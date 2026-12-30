using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Source.Scripts.Utility.Inspector;
using UnityEditor;
using UnityEngine;

namespace Source.Scripts.Utility.Inspector.Editor
{
    [InitializeOnLoad]
    [CanEditMultipleObjects]
    [CustomEditor(typeof(MonoBehaviour), true, isFallback = true)]
    public sealed class InspectorButtonDrawer : UnityEditor.Editor
    {
        private const BindingFlags DeclaredMethodFlags = BindingFlags.Instance
            | BindingFlags.Public
            | BindingFlags.NonPublic
            | BindingFlags.DeclaredOnly;

        private static readonly Dictionary<Type, IReadOnlyList<InspectorButtonMethod>> MethodsByType = new();
        private static readonly ConditionalWeakTable<UnityEditor.Editor, Dictionary<MethodInfo, object[]>> ArgumentsByEditor = new();

        static InspectorButtonDrawer()
        {
            UnityEditor.Editor.finishedDefaultHeaderGUI += DrawButtonsForCustomEditor;
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            DrawButtons(this);
        }

        private static void DrawButtonsForCustomEditor(UnityEditor.Editor editor)
        {
            if (editor is InspectorButtonDrawer or ScriptableObjectInspectorButtonDrawer)
                return;

            DrawButtons(editor);
        }

        internal static void DrawButtons(UnityEditor.Editor editor)
        {
            if (editor.target == null)
                return;

            IReadOnlyList<InspectorButtonMethod> methods = GetMethods(editor.target.GetType());

            if (methods.Count == 0)
                return;

            EditorGUILayout.Space();

            HashSet<string> drawnGroups = new();

            foreach (InspectorButtonMethod method in methods)
            {
                if (method.Group == null)
                {
                    DrawMethod(editor, method);
                    continue;
                }

                if (drawnGroups.Add(method.Group) == false)
                    continue;

                DrawGroup(editor, methods, method.Group);
            }

            EditorGUILayout.Space();
        }

        private static void DrawGroup(UnityEditor.Editor editor, IReadOnlyList<InspectorButtonMethod> methods, string group)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField(group, EditorStyles.boldLabel);

                foreach (InspectorButtonMethod method in methods)
                {
                    if (method.Group == group)
                        DrawMethod(editor, method);
                }
            }
        }

        private static void DrawMethod(UnityEditor.Editor editor, InspectorButtonMethod method)
        {
            if (method.Space > 0f)
                EditorGUILayout.Space(method.Space);

            if (method.Header != null)
                EditorGUILayout.LabelField(method.Header, EditorStyles.boldLabel);

            if (method.Parameters.Length == 0)
            {
                DrawInvokeButton(editor, method, Array.Empty<object>());
                return;
            }

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                object[] arguments = GetArguments(editor, method);

                if (method.CanInvoke)
                    DrawParameterFields(method.Parameters, arguments);
                else
                    EditorGUILayout.HelpBox(method.Error, MessageType.Warning);

                DrawInvokeButton(editor, method, arguments);
            }
        }

        private static void DrawParameterFields(ParameterInfo[] parameters, object[] arguments)
        {
            for (int index = 0; index < parameters.Length; index++)
            {
                ParameterInfo parameter = parameters[index];
                GUIContent label = new(ObjectNames.NicifyVariableName(parameter.Name));

                if (parameter.ParameterType == typeof(int))
                    arguments[index] = EditorGUILayout.IntField(label, (int)arguments[index]);
                else if (parameter.ParameterType == typeof(float))
                    arguments[index] = EditorGUILayout.FloatField(label, (float)arguments[index]);
                else if (parameter.ParameterType == typeof(bool))
                    arguments[index] = EditorGUILayout.Toggle(label, (bool)arguments[index]);
                else if (parameter.ParameterType == typeof(string))
                    arguments[index] = EditorGUILayout.TextField(label, (string)arguments[index]);
            }
        }

        private static void DrawInvokeButton(
            UnityEditor.Editor editor,
            InspectorButtonMethod method,
            object[] arguments)
        {
            GUIContent content = new(method.Label, method.Error ?? method.Tooltip);

            using (new EditorGUI.DisabledScope(method.CanInvoke == false))
            {
                if (GUILayout.Button(content))
                    Invoke(method.Method, editor.targets, arguments);
            }
        }

        private static object[] GetArguments(UnityEditor.Editor editor, InspectorButtonMethod method)
        {
            Dictionary<MethodInfo, object[]> argumentsByMethod = ArgumentsByEditor.GetOrCreateValue(editor);

            if (argumentsByMethod.TryGetValue(method.Method, out object[] arguments))
                return arguments;

            arguments = method.CreateDefaultArguments();
            argumentsByMethod.Add(method.Method, arguments);
            return arguments;
        }

        private static IReadOnlyList<InspectorButtonMethod> GetMethods(Type componentType)
        {
            if (MethodsByType.TryGetValue(componentType, out IReadOnlyList<InspectorButtonMethod> methods))
                return methods;

            List<Type> typeHierarchy = new();
            Type currentType = componentType;

            while (currentType != null && currentType != typeof(UnityEngine.Object))
            {
                typeHierarchy.Add(currentType);
                currentType = currentType.BaseType;
            }

            typeHierarchy.Reverse();

            List<InspectorButtonMethod> discoveredMethods = new();

            foreach (Type type in typeHierarchy)
            {
                MethodInfo[] declaredMethods = type.GetMethods(DeclaredMethodFlags);
                Array.Sort(declaredMethods, CompareMethods);

                foreach (MethodInfo method in declaredMethods)
                {
                    InspectorButtonAttribute attribute = method.GetCustomAttribute<InspectorButtonAttribute>(false);

                    if (attribute == null)
                        continue;

                    discoveredMethods.Add(new InspectorButtonMethod(method, attribute));
                }
            }

            MethodsByType.Add(componentType, discoveredMethods);
            return discoveredMethods;
        }

        private static int CompareMethods(MethodInfo left, MethodInfo right)
        {
            return left.MetadataToken.CompareTo(right.MetadataToken);
        }

        private static void Invoke(MethodInfo method, UnityEngine.Object[] targets, object[] arguments)
        {
            if (Application.isPlaying == false)
                Undo.RecordObjects(targets, $"Invoke {method.Name}");

            foreach (UnityEngine.Object target in targets)
            {
                if (target == null)
                    continue;

                try
                {
                    method.Invoke(target, arguments);

                    if (Application.isPlaying == false)
                    {
                        if (target is Component component)
                            PrefabUtility.RecordPrefabInstancePropertyModifications(component);

                        EditorUtility.SetDirty(target);
                    }
                }
                catch (TargetInvocationException exception) when (exception.InnerException != null)
                {
                    Debug.LogException(exception.InnerException, target);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception, target);
                }
            }
        }

        private sealed class InspectorButtonMethod
        {
            public InspectorButtonMethod(MethodInfo method, InspectorButtonAttribute attribute)
            {
                Method = method;
                Parameters = method.GetParameters();
                Group = GetOptionalText(method.GetCustomAttribute<InspectorButtonGroupAttribute>(false)?.Name);
                Header = GetOptionalText(method.GetCustomAttribute<InspectorHeaderAttribute>(false)?.Header);
                Tooltip = GetOptionalText(method.GetCustomAttribute<InspectorTooltipAttribute>(false)?.Tooltip);
                Space = Mathf.Max(0f, method.GetCustomAttribute<InspectorSpaceAttribute>(false)?.Height ?? 0f);
                Label = string.IsNullOrWhiteSpace(attribute.Label)
                    ? ObjectNames.NicifyVariableName(method.Name)
                    : attribute.Label;

                if (method.ContainsGenericParameters)
                    Error = "InspectorButton does not support generic methods.";
                else if (method.IsAbstract)
                    Error = "InspectorButton cannot invoke an abstract method.";
                else
                    Error = GetParameterError(Parameters);
            }

            public MethodInfo Method { get; }

            public ParameterInfo[] Parameters { get; }

            public string Group { get; }

            public string Header { get; }

            public string Tooltip { get; }

            public float Space { get; }

            public string Label { get; }

            public string Error { get; }

            public bool CanInvoke => Error == null;

            public object[] CreateDefaultArguments()
            {
                object[] arguments = new object[Parameters.Length];

                for (int index = 0; index < Parameters.Length; index++)
                    arguments[index] = GetDefaultValue(Parameters[index]);

                return arguments;
            }

            private static string GetOptionalText(string value)
            {
                return string.IsNullOrWhiteSpace(value) ? null : value;
            }

            private static string GetParameterError(ParameterInfo[] parameters)
            {
                foreach (ParameterInfo parameter in parameters)
                {
                    Type parameterType = parameter.ParameterType;
                    bool isSupported = parameterType == typeof(int)
                        || parameterType == typeof(float)
                        || parameterType == typeof(bool)
                        || parameterType == typeof(string);

                    if (isSupported == false)
                        return $"InspectorButton does not support parameter '{parameter.Name}' of type {parameterType.Name}.";
                }

                return null;
            }

            private static object GetDefaultValue(ParameterInfo parameter)
            {
                if (parameter.HasDefaultValue)
                {
                    object defaultValue = parameter.DefaultValue;
                    bool hasUsableDefaultValue = defaultValue != null
                        && defaultValue != DBNull.Value
                        && defaultValue != Type.Missing;

                    if (hasUsableDefaultValue)
                        return defaultValue;
                }

                if (parameter.ParameterType == typeof(string))
                    return string.Empty;

                return Activator.CreateInstance(parameter.ParameterType);
            }
        }
    }

    [CanEditMultipleObjects]
    [CustomEditor(typeof(ScriptableObject), true, isFallback = true)]
    public sealed class ScriptableObjectInspectorButtonDrawer : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            InspectorButtonDrawer.DrawButtons(this);
        }
    }
}
