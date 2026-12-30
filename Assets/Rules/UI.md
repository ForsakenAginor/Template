# Игровой интерфейс

- Создавай runtime UI на uGUI (`Canvas`, `RectTransform`, `UnityEngine.UI`) и TextMesh Pro. IMGUI допустим для editor-only инструментов на API Unity Editor.
- Для заголовков, кнопок и основного текста используй установленный TMP-шрифт `Assets/_Game/Fonts/Code New Roman SDF.asset`.
- Для новых игровых Canvas используй `Canvas Scaler` → `Scale With Screen Size`, `Reference Resolution` `720×1280` в портретной ориентации и `Screen Match Mode` → `Expand`. Задавай размеры и отступы в единицах базового макета. Используй anchors и layout-компоненты. У элементов, закреплённых у краёв, учитывай safe area.
