# STATUS.md

## Проект: Pixel Witcher Robot (рабочее название)
3D-игра в стиле «Ведьмака», пиксельная 3D-графика, открытый мир, ГГ — робот.

## Текущее состояние
- [x] Плагин @heretek-ai/unity.gamedev.kit установлен.
- [x] /unity-bootstrap выполнен частично (skill packs, OpenSpec CLI, Operator Helper установлены; OpenSpec init и Operator Helper для OpenCode V2 — см. DECISIONS).
- [x] Агенты созданы в `.opencode/agents/`: producer, unity-dev, game-designer, narrative, qa, overseer.
- [x] OpenSpec инициализирован в папке проекта.
- [x] Каркас C#-скриптов создан: PlayerController, Item, Inventory, Quest, QuestManager, DialogueNode, DialogueManager.
- [x] Пиксельный 3D-шейдер создан: Assets/Shaders/Pixel3D.shader.
- [x] Документация: GDD.md, DECISIONS.md.
- [ ] Проект Unity (URP) создан — блокер: Unity Editor не установлен на машине.
- [ ] Пиксельный 3D-шейдер — не начато.
- [ ] Инвентарь — не начато.
- [ ] Тестовая сцена Terrain 200×200 — не начато.
- [ ] QuestManager + диалоги — не начато.
- [ ] Импорт робота и анимации — не начато.

## Блокеры
1. Unity Editor не установлен. Требуется установка Unity Hub + Unity 6 (URP) пользователем.
2. OpenSpec init не выполнен: запуск в домашней папке запрещён; нужно выполнить в папке проекта.
3. Operator Helper для OpenCode V2 не установлен (команда opencode plugin add недоступна в PATH внутри хелпера).

## Следующие шаги (по приоритету)
1. Установить Unity Editor (пользователь).
2. Создать проект Unity URP в `PixelWitcherRobot/UnityProject`.
3. Выполнить `openspec init` в папке проекта.
4. Настроить пиксельный 3D-шейдер.
5. Реализовать движение робота + базовые анимации.
6. Реализовать инвентарь (официальный пример Unity).
7. Тестовая сцена Terrain 200×200.
8. QuestManager + простое дерево диалогов.

## Автономные решения overseer
- Пока Unity недоступен — генерировать C#-скрипты и структуру проекта как файлы, чтобы после установки Unity их можно было просто скопировать.