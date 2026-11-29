# Career Fair 3D

שלב בעולם תלת-ממדי (טרין, תנועה תלת-ממדית) שנבנה **בנפרד** מהמשחק הראשי [The Next Interview](https://github.com/SagiAdi/The-Next-Interview-Game).
זה "יריד התעסוקה": המועמד רץ בשטח הררי, אוסף 5 פרויקטים לתיק העבודות ואז מגיע ללוח המשרות לפני שהזמן נגמר. בדרך רודפות אחריו "הסחות דעת" (שלוש דמויות) שמפעילות אותו בכל פעם שהן תופסות אותו - ואז הוא מאבד 10 שניות.

- משחק ב-itch: (https://adisagi.itch.io/career-fair-3d)R
- המשחק הראשי (2D): https://github.com/SagiAdi/The-Next-Interview-Game
- משחק ב-itch של המשחק הראשי: https://adisagi.itch.io/thenextinterview

## איך משחקים
| מקש | פעולה |
|---|---|
| W A S D / חיצים | תנועה בעולם התלת-ממדי |
| Space | קפיצה |
| Q / E (או עכבר) | סיבוב המצלמה |
| H (להחזיק) | מציג קו מסלול (A*) אל לוח המשרות |
| R | עולם חדש (seed חדש) |
| Enter | אותו עולם מחדש |

מטרה: לאסוף את כל הפרויקטים (קוביות צהובות מסתובבות), ואז להגיע ללוח המשרות לפני שנגמר הזמן (180 שניות). כל עולם נוצר אקראית מ-seed, והמספר מוצג למעלה ("Level").

## איך מריצים
1. Unity 6000.6.7f1 (או גרסה קרובה). פותחים את התיקייה בתור פרויקט.
2. בתפריט: **Tools > Career Fair > Create Everything** (יוצר הגדרות URP, חומרים וסצנת Main).
3. פותחים את הסצנה `Assets/Scenes/Main` ולוחצים Play.
4. בדיקות: **Window > General > Test Runner > EditMode > Run All** (61 בדיקות).
5. בנייה לדפדפן: **Tools > Career Fair > Build WebGL** (הפלט ב-`Builds/WebGL`).

## מה נדרש במטלה ואיפה זה ממומש
המטלה: שלב אחד בממד אחר (3D), עם **מציאת מסלול (path finding)**, **מכונת מצבים (state machine)** ו**יצירת שלב אקראי**.

| דרישה | איפה בקוד |
|---|---|
| עולם תלת-ממדי עם טרין | [TerrainBuilder.Build](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Game/TerrainBuilder.cs#L13-L38) בונה Terrain של Unity מ-[HeightMap.Generate](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/HeightMap.cs#L8-L47) (רעש פרלין פרקטלי עם טבעת הרים) וצובע דשא/סלע/חול לפי שיפוע וגובה |
| תנועה תלת-ממדית | [PlayerController](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Game/PlayerController.cs#L6-L126) (CharacterController: תנועה, קפיצה, כבידה, שיפועים) ו-[ThirdPersonCamera](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Game/ThirdPersonCamera.cs#L4-L61) |
| מציאת מסלול | [AStar.FindPath](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/AStar.cs#L13-L54) (8 כיוונים, היוריסטיקה אוקטילית [Heuristic](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/AStar.cs#L70-L75), בלי חיתוך פינות) על [NavGrid](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/NavGrid.cs#L6-L164); הגריד נבנה מהטרין ב-[NavGrid.FromHeights](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/NavGrid.cs#L63-L83) - משבצת חסומה אם השיפוע גדול מ-maxSlope; תור עדיפויות ב-[MinHeap](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/MinHeap.cs#L6-L83) |
| מכונת מצבים | [StateMachine](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/StateMachine.cs#L16-L69) גנרית; ההחלטות של הרודף ב-[ChaserBrain.Next](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/ChaserBrain.cs#L20-L49) (Patrol / Chase / Search / Cooldown); חיבור ל-Unity ב-[Chaser](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Game/Chaser.cs#L6-L184) (הגדרת מצבים: [שורות](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Game/Chaser.cs#L29-L49), חישוב מסלול: [שורות](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Game/Chaser.cs#L136-L153)) |
| יצירת שלב אקראי | [LevelGenerator.Generate](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/LevelGenerator.cs#L13-L48): מיקום פרויקטים, לוח משרות ורודפים לפי seed; [PlaceObstacles](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/LevelGenerator.cs#L70-L97) מוסיף עצים ובתים בלי לנתק את העולם (בדיקת קישוריות מדויקת); [Verify](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/LevelGenerator.cs#L136-L158) בודק עם A* שהכול נגיש |
| חוקי המשחק | [GameRules](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/GameRules.cs#L12-L68) - אוסף, טיימר, קנס, ניצחון/הפסד (בלי תלות ב-Unity) |
| בניית העולם בזמן ריצה | [GameBootstrap.Build](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Game/GameBootstrap.cs#L86-L172) |
| רמז מסלול | [RouteHint](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Game/RouteHint.cs#L7-L74) - מצייר את מסלול ה-A* לאורך הטרין כשמחזיקים H |

## איך זה עובד (תכנון)
- **כל העולם נבנה בקוד** ללא קבצי אמנות: הטרין, הטקסטורות, העצים והבתים נוצרים בזמן ריצה, ולכן אפשר ליצור עולם חדש בלחיצת R.
- **הלוגיקה נפרדת מ-Unity**: `AStar`, `NavGrid`, `StateMachine`, `ChaserBrain`, `HeightMap`, `LevelGenerator`, `GameRules` הן מחלקות טהורות (בלי MonoBehaviour), ולכן ניתנות לבדיקה ב-EditMode.
- **רכיבים קטנים וניתנים לכוונון מהעורך**: [WorldSettings](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Game/WorldSettings.cs#L5-L31) ו-[ChaserSettings](https://github.com/sagigile/Career-Fair-3D/blob/main/Assets/Scripts/Core/ChaserSettings.cs#L5-L26) ו-`LevelSettings` הם שדות `[Serializable]` עם Tooltip שמופיעים ב-Inspector של האובייקט `Game` (גודל עולם, גובה הרים, שיפוע מקסימלי, מספר פרויקטים, מספר רודפים, טווח ראייה, מהירויות, קנס זמן ועוד) - אין קבועים נסתרים בקוד.
- **הרודף** (state machine): *Patrol* - הולך בין נקודות; רואה את השחקן בטווח sightRadius -> *Chase* (מחשב A* מחדש כל 0.5 שניות); איבד אותו (מעבר ל-loseRadius) -> *Search* (הולך למקום האחרון שבו ראה אותו); תפס -> *Cooldown* (מנוחה קצרה אחרי התפיסה) ואז חוזר ל-Patrol.
- **שלב אקראי אך הוגן**: אחרי היצירה נבדק ש-(1) כל הפרויקטים ולוח המשרות נגישים מנקודת ההתחלה ב-A*, (2) המכשולים לא חוסמים את העולם, (3) יש מרחק מינימלי בין הפריטים, (4) אזור התחלה בטוח ללא רודפים.

## בדיקות יחידה (EditMode, 61 בדיקות)
| קובץ | מה נבדק |
|---|---|
| [AStarTests](Assets/Tests/EditMode/AStarTests.cs) | מסלול קצר ביותר, עקיפת מכשולים, אין מסלול, אלכסונים בלי חיתוך פינות, עלות |
| [MinHeapTests](Assets/Tests/EditMode/MinHeapTests.cs) | סדר הוצאה, כפילויות, ריקנות |
| [NavGridTests](Assets/Tests/EditMode/NavGridTests.cs) | בניית גריד משיפועים, שכנים, חסימה |
| [StateMachineTests](Assets/Tests/EditMode/StateMachineTests.cs) | מעברים, Enter/Exit, מצב לא מוכר |
| [ChaserBrainTests](Assets/Tests/EditMode/ChaserBrainTests.cs) | כל המעברים Patrol/Chase/Search/Cooldown |
| [HeightMapTests](Assets/Tests/EditMode/HeightMapTests.cs) | דטרמיניסטיות לפי seed, טווח ערכים, טבעת הרים |
| [LevelGeneratorTests](Assets/Tests/EditMode/LevelGeneratorTests.cs) | נגישות, מרחקים, מכשולים לא מנתקים, אותו seed = אותו שלב |
| [GameRulesTests](Assets/Tests/EditMode/GameRulesTests.cs) | איסוף, טיימר, קנס, ניצחון רק עם כל הפרויקטים |
| [WorldMapperTests](Assets/Tests/EditMode/WorldMapperTests.cs) | המרה בין משבצות לעולם ובחזרה |

## קישור למשחק הראשי
פרויקט זה הוא "השלב בממד אחר" של [The Next Interview](https://github.com/SagiAdi/The-Next-Interview-Game): אותו נושא (חיפוש עבודה, תיק עבודות, הסחות דעת), בגרסה תלת-ממדית.
