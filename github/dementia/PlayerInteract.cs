using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerInteract : SoundManager
{
	public static PlayerInteract Instance;

	[Header("Arrays")]
	public Dialogue_[] dialogue;
	public Queue<GameObject> items;
	[SerializeField] private List<string> tags = new List<string> { 
		"House", "RespawnTrigger", "Untagged", "BoxSpawnTrigger",
		"MonsterTeleport", "WoodFloor", "GrassFloor", "grillSpawner"
	};

	[SerializeField] private List<string> names_theDest2 = new List<string> {
		"Grocery basket", "Box for clothes", "Box for dishes", "Box for flowers",
		"Box for arts", "Pie"
	};
	//public List<bool> product;

	[Header("Positions")]
	public int _ind = 0;
	public Transform homePos, streetPos, streetPos2, shopPos;
	public string PlayerPosition = "House";

	[Header("Objects")]
	public playerCamRotate cam;
	public PlayerCameraShaker playerShaker;
	private DialogueManager dm => FindObjectOfType<DialogueManager>();
	private LocalizationManager lm => FindObjectOfType<LocalizationManager>();
	public CoffeeMachine_ coffeeMachine;
	public Mug mug;
	private RandomSpawner randomSpawner;
	public GameObject crosshair;
	private sofa Sofa;
	//[SerializeField] private Sink sink1, sink2;
	private Sink[] sinks;

	[Header("Points")]
	public GameObject theDest;
	public GameObject theDest2;
	public Transform dropPoint;
	
	[Header("Texts")]
	public TextMeshProUGUI ItemName;
	public TextMeshProUGUI ItemNameOnPickup;
	public TextMeshProUGUI InteractableText;
	public TextMeshProUGUI DropText;
	public TextMeshProUGUI messageText;

	[Header("Booleans")]
	public bool pickup;
	public bool picked = false;
	public bool desk_picked = false;
	public bool isCoffee = false;
	public bool isTheDest2 = false;
	private bool isPickingUp = false;
	private bool isBoxSpawnTrigger = false; // ����������, ������� �������� �� ������� ������� �� ������ ���

	private Camera mainCam;

	GameObject i; //used;
	GameObject used;

	private int layerToIgnore;
	private int layerMask; 

	int trashOnFloorDestroyed = 0;
	private void Awake()
	{
		Instance = this;
		layerMask = ~LayerMask.GetMask("Static box", "InvisibleForPlayer");

		//layerMask = ~(1 << layerToIgnore);
	}
	private void Start()
	{
		crosshair.gameObject.GetComponent<SpriteRenderer>().size = new Vector2(15f, 15f);
		ItemName.text = "";
		InteractableText.text = "";
		DropText.text = "";
		messageText.text = "";
		ItemNameOnPickup.text = "";
		items = new Queue<GameObject>();
		randomSpawner = FindObjectOfType<RandomSpawner>();
		Sofa = FindObjectOfType<sofa>();
		sinks = FindObjectsOfType<Sink>();
		PlayerPosition = "House";
		mainCam = Camera.main;
	}

	private int cntBoxDishesItems = 0, cntBoxFlowerItems = 0, cntBoxArtItems = 0;
	private int cntWateringFlowersDone = 0;
	private bool isDialogueStarted = false;
	private bool ChairDialogueIsFinished = false;
	private bool isSceneActivatedDay4 = false;
	void Update()
	{
		if (isTheDest2) ItemNameOnPickup.text = "" + NameForItem.Instance.ReturnName(theDest2.transform.GetChild(1).name, lm.GetLanguage());
		//else if (pickup) ItemNameOnPickup.text = "" + theDest.transform.GetChild(1).name.ToString();
		else if (pickup) ItemNameOnPickup.text = "" + NameForItem.Instance.ReturnName(theDest.transform.GetChild(1).name, lm.GetLanguage());

		RaycastHit hit;

		// Проверяем, есть ли Render Texture в камере
		int screenWidth = mainCam.targetTexture ? mainCam.targetTexture.width : Screen.width;
		int screenHeight = mainCam.targetTexture ? mainCam.targetTexture.height : Screen.height;

		Ray ray = Camera.main.ScreenPointToRay(new Vector2(screenWidth / 2, screenHeight / 2));

		if (dm.returnActiveDialogue())
			return;

		if (Physics.Raycast(ray, out hit, 2f, layerMask))
		{
			// null:
			if (tags.Contains(hit.collider.tag))
			{
				ItemName.text = "";
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(7f, 7f);
				InteractableText.text = "";
				Cursor.lockState = CursorLockMode.Locked;
				cam.enabled = true;
			} 
			else
			{
				ItemName.text = "" + NameForItem.Instance.ReturnName(hit.collider.name, lm.GetLanguage());
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
			}
			// switch
			if (hit.collider.tag == "switch")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'E' to turn on/off light";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'У' чтобы вкл/выкл свет";
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
				if (Input.GetKeyDown(KeyCode.E))
				{
					hit.collider.transform.GetComponent<Switcher>().Switch();
					//switcher[ind_s].Switch(); // ���������/�������� ����
				}
			}
			// door
			else if (hit.collider.tag == "door") 
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'E' to open/close";
				if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'У' чтобы открыть/закрыть";
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
				if (Input.GetKeyDown(KeyCode.E))
				{
					hit.collider.transform.GetComponent<Door>().setState();
					if (hit.collider.transform.GetComponent<DoorBeforeStorageRoom>() == true)
					{
						if (Quests.QInstance.isQuestCompleted("DrinkAlcohol") && !isSceneActivatedDay4)
						{
							playSound(sounds[0], k: 7);	
							playerControl.Instance.enabled = false; // ����� �� ����� ������
							EventtManager.Instance.Human.gameObject.SetActive(true);
							EventtManager.Instance.Human.transform.position = DoorBeforeStorageRoom.Instance.points[2].position; // ������������� �������� � ���������� �����
							EventtManager.Instance.Human.moveStarted = true; // ���������� ��� ������
							StartCoroutine(DoorBeforeStorageRoom.Instance.SceneDoorOpenClose()); // ��������� ����� � �������� � ��������� ����� ��������� ���.
							isSceneActivatedDay4 = true;
						}
					}
				}
			}
			// exit door event
			if (hit.collider.tag == "Event_exit")
			{
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
				if (hit.collider.transform.GetComponent<Door>().isLocked) // ���� ����� �������
				{
					if (lm.GetLanguage() == "en")
						InteractableText.text = "Press 'E' to go outside";
					else if (lm.GetLanguage() == "ru")
						InteractableText.text = "Нажмите 'У' чтобы выйти";
					if (Input.GetKeyDown(KeyCode.E))
					{
						ExitDoor.Instance.Interact();
					}
				}
				else
				{
					if (lm.GetLanguage() == "en")
						InteractableText.text = "Press 'E' to open/close";
					if (lm.GetLanguage() == "ru")
						InteractableText.text = "Нажмите 'У' чтобы открыть/закрыть";
					if (Quests.QInstance.questsCompleted + 3 == Quests.QInstance.allQuests)
					{
						hit.collider.transform.GetComponent<Door>().isLocked = false;
					}

					if (Input.GetKeyDown(KeyCode.E))
					{
						hit.collider.transform.GetComponent<Door>().setState();
						Quests.QInstance.setDone("OpenTheDoor");
					}
				}
			}
			// exit
			else if (hit.collider.tag == "exit")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'E' to go outside";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'У' чтобы выйти";
				if (Input.GetKeyDown(KeyCode.E))
					ExitDoor.Instance.Interact();
			}
			// gate
			else if (hit.collider.tag == "gate")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'E' to go to the store";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'У' чтобы пойти в магазин";
				if (Input.GetKeyDown(KeyCode.E))
					GateDoor.Instance.Interact();
			}
			//entrace
			else if (hit.collider.tag == "entrance")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'E' to return home";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'У' чтобы вернуться домой";
				if (Input.GetKeyDown(KeyCode.E))
					EntranceDoor.Instance.Interact();
				
			}
			// magazine door
			else if (hit.collider.tag == "magazine")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'E' to return home";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'У' чтобы вернуться домой";
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
				if (Input.GetKeyDown(KeyCode.E))
				{
					MagzineDoor.Instance.Interact();
				}
			}
			// coffee machine
			else if (hit.collider.tag == "coffeeMachine")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "I need a mug to make coffee";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Мне нужна кружка, чтобы сделать кофе";
				if (isCoffee)
				{
					InteractableText.text = (lm.GetLanguage() == "en") ? "Press 'E' to make coffee" : "Нажмите 'У' чтобы сделать кофе";
					crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
					if (Input.GetKeyDown(KeyCode.E))
					{
						//Debug.Log("���� ������!");
						coffeeMachine.Interact2(); // ��������� ������
					}
				}
			}
			//shop
			else if (hit.collider.tag == "ShopItem")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to collect";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы положить в корзину";
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
				if (Input.GetMouseButtonDown(0) && isTheDest2)
				{
					string clickedName = hit.collider.name;
					groceryBasket.Instance.ItemWithKey(clickedName);

					GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("ShopItem");

					foreach (GameObject obj in taggedObjects)
					{
						if (obj.name == clickedName)
						{
							if (obj.TryGetComponent<Outline>(out Outline outline))
							{
								outline.enabled = false;
							}
							else if (obj.GetComponentInParent<Outline>() is Outline parentOutline)
							{
								parentOutline.enabled = false;
							}
						}
					}
					//i = hit.collider.GetComponent<ItemIndex>().index;
					//used = i;
					//pickup = true;
				}
			}
			// balcony
			else if (hit.collider.tag == "Balcony")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'E' to interact";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'У' чтобы взаимодействовать";
				if (Input.GetKeyDown(KeyCode.E))
				{
					start_dialogue("BalconyDialogue");
				}
			}
			// Chair in 2nd day
			else if (hit.collider.tag == "Chair")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to interact";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы взаимодействовать";
				if (Input.GetMouseButtonDown(0))
				{
					if (!ChairDialogueIsFinished)
						start_dialogue("ChairDialogue");
					else
						PickUpTheDest2(hit);
					ChairDialogueIsFinished = true;
				}
			}
			// NPC
			else if (hit.collider.tag == "NPC")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to talk";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы поговорить";
				if (Input.GetMouseButtonDown(0))
				{
					//dialogue[hit.collider.GetComponent<NPC>().dialogueIndex].StartDialogue();
					dm.StartDialogueByKey(hit.collider.GetComponent<NPC>().dialogueKey);
					if (hit.collider.GetComponent<SmoothRotation>() != null)
						hit.collider.GetComponent<SmoothRotation>().isTalking = true; // ������� � ������� ������
					if (hit.collider.GetComponent<NeighbourFromDay3>() != null) // ���� ������� � ������� 
						hit.collider.GetComponent<NeighbourFromDay3>().isTalked = true;
					hit.collider.GetComponent<NPC>().long_wait(); // ��������� NPC 
				}
			}
			// sofa
			else if (hit.collider.tag == "Sofa")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'E' to sleep";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'У' чтобы спать";
				

				string day = SceneManager.GetActiveScene().name;
				if (Input.GetKeyDown(KeyCode.E))
					Sofa.Interact(day);
			}
			// sink
			else if (hit.collider.tag == "sink")
			{
				if (theDest.transform.childCount > 1 && (theDest.transform.GetChild(1).name == "Watering can" || theDest.transform.GetChild(1).name == "Лейка"))
				{
					InteractableText.text = (lm.GetLanguage() == "en") ? "Press 'LMB' to collect water" : "Нажмите 'ЛКМ' чтобы набрать воды";

					if (Input.GetMouseButtonDown(0))
					{
						hit.collider.transform.GetComponent<Sink>().Interact2();
					}

				}
				else
                {
					InteractableText.text = (lm.GetLanguage() == "en") ? "Press 'E' to on/off" : "Нажмите 'У' чтобы вкл/выкл";
					if (Input.GetKeyDown(KeyCode.E))
						hit.collider.transform.GetComponent<Sink>().Interact();
				}
				
			}
			// box Tshirt
			else if (hit.collider.tag == "BoxItem_Tshirts")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to collect";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы собрать";
				
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
				if (isTheDest2 && theDest2.transform.GetChild(1).transform.tag == "BoxForShirts")
				{
					if (Input.GetMouseButtonDown(0))
					{
						Destroy(hit.collider.gameObject);
						dm.StartDialogueByKey("AllPackded");
						theDest2.transform.GetComponentInChildren<RespawnBoxOnPlace>().isDone = true;
					}
				}
				else if (isTheDest2 && theDest2.transform.GetChild(1).transform.tag != "BoxForShirts")
				{
					if (Input.GetMouseButtonDown(0))
					{
						start_dialogue("AnotherBox");
						// messageText.text = "I need another box";
						// hideMessage();
					}
				}
			}
			// box dishes
			else if (hit.collider.tag == "BoxItem_dishes")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to collect";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы собрать";
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
				if (isTheDest2 && theDest2.transform.GetChild(1).transform.tag == "BoxForDishes")
				{
					if (Input.GetMouseButtonDown(0))
					{
						Destroy(hit.collider.gameObject);
						cntBoxDishesItems++;

						if (cntBoxDishesItems >= 4)
						{
							dm.StartDialogueByKey("AllPackded");
							theDest2.transform.GetComponentInChildren<RespawnBoxOnPlace>().isDone = true;
						}
					}
				}
				else if (isTheDest2 && theDest2.transform.GetChild(1).transform.tag != "BoxForDishes")
				{
					if (Input.GetMouseButtonDown(0))
					{
						start_dialogue("AnotherBox");
						//messageText.text = "I need another box";
						//hideMessage();
					}
				}
			}
			// box flowers
			else if (hit.collider.tag == "BoxItem_flower")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to collect";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы собрать";
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
				if (isTheDest2 && theDest2.transform.GetChild(1).transform.tag == "BoxForFlowers")
				{
					if (Input.GetMouseButtonDown(0))
					{
						Destroy(hit.collider.gameObject);
						cntBoxFlowerItems++;

						if (cntBoxFlowerItems >= 4)
						{
							dm.StartDialogueByKey("AllPackded");
							theDest2.transform.GetComponentInChildren<RespawnBoxOnPlace>().isDone = true;
						}
					}
				}
				else if (isTheDest2 && theDest2.transform.GetChild(1).transform.tag != "BoxForFlowers")
				{
					if (Input.GetMouseButtonDown(0))
					{
						start_dialogue("AnotherBox");
						//messageText.text = "I need another box";
						//hideMessage();
					}
				}
			}
			// box flowers
			else if (hit.collider.tag == "BoxItem_arts")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to collect";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы собрать";
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
				if (isTheDest2 && theDest2.transform.GetChild(1).transform.tag == "BoxForArts")
				{
					if (Input.GetMouseButtonDown(0))
					{
						Destroy(hit.collider.gameObject);
						cntBoxArtItems++;

						if (cntBoxArtItems >= 2)
						{
							dm.StartDialogueByKey("AllPackded");
							theDest2.transform.GetComponentInChildren<RespawnBoxOnPlace>().isDone = true;
						}
					}
				}
				else if (isTheDest2 && theDest2.transform.GetChild(1).transform.tag != "BoxForArts")
				{
					if (Input.GetMouseButtonDown(0))
					{
						start_dialogue("AnotherBox");
						//messageText.text = "I need another box";
						//hideMessage();
					}
				}
			}
			// salesman
			else if (hit.collider.tag == "salesman")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to buy";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы купить продукты";
				
				if (hit.collider.GetComponent<NPC>().isCanTalking)
				{
					if (lm.GetLanguage() == "en")
						InteractableText.text = "Press 'LMB' to talk";
					else if (lm.GetLanguage() == "ru")
						InteractableText.text = "Нажмите 'ЛКМ' чтобы поговорить";
					
					if (Input.GetMouseButtonDown(0))
						dm.StartDialogueByKey(hit.collider.GetComponent<NPC>().dialogueKey);
					//dialogue[hit.collider.GetComponent<NPC>().dialogueIndex].StartDialogue();

				}

			}
			// bowl
			else if (hit.collider.tag == "bowl")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "I need to add some ingridients here";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Мне нужно добавить ингридиенты сюда";
				
				if (Input.GetMouseButtonDown(0) && !pickup)
				{
					// ������ ����� ����� � ����
					if ((bowl.Instance.isAllIngridients() || bowl.Instance.isCanPickup) && !isPickingUp) // ���� ��� ����������� ��������
					{
						PickUpTheDest(hit);
					}
					else
					{
						if (!pickup && !bowl.Instance.isCanPickup)
						{
							start_dialogue("ThePie");
							//messageText.text = "I cant to pickup the pie now";
							//hideMessage();
						}
					}

				}
				if (Input.GetMouseButtonDown(0) && pickup && theDest.transform.GetChild(1).transform.name == "Milk" && !bowl.Instance.isMilk) // �������
					{
						if (lm.GetLanguage() == "en")
							InteractableText.text = "Press 'LMB' to add";
						else if (lm.GetLanguage() == "ru")
							InteractableText.text = "Нажмите 'ЛКМ' чтобы добавить";
						Transform obj = theDest.transform.GetChild(1);
						Drop();
						Destroy(obj.gameObject);

						bowl.Instance.isMilk = true;
						bowl.Instance.Interact();
					}
				else if (Input.GetMouseButtonDown(0) && pickup && theDest.transform.GetChild(1).transform.name == "Salt" && !bowl.Instance.isSalt) // �������
					{
						if (lm.GetLanguage() == "en")
							InteractableText.text = "Press 'LMB' to add";
						else if (lm.GetLanguage() == "ru")
							InteractableText.text = "Нажмите 'ЛКМ' чтобы добавить";
						Transform obj = theDest.transform.GetChild(1);
						Drop();
						Destroy(obj.gameObject);

						bowl.Instance.isSalt = true;
						bowl.Instance.Interact();
					}
				else if (Input.GetMouseButtonDown(0) && pickup && theDest.transform.GetChild(1).transform.name == "Sugar" && !bowl.Instance.isSugar) // �������
					{
						if (lm.GetLanguage() == "en")
							InteractableText.text = "Press 'LMB' to add";
						else if (lm.GetLanguage() == "ru")
							InteractableText.text = "Нажмите 'ЛКМ' чтобы добавить";
						Transform obj = theDest.transform.GetChild(1);
						Drop();
						Destroy(obj.gameObject);

						bowl.Instance.isSugar = true;
						bowl.Instance.Interact();
					}
				else if (Input.GetMouseButtonDown(0) && pickup && theDest.transform.GetChild(1).transform.name == "Eggs" && !bowl.Instance.isEggs) // �������
					{
						if (lm.GetLanguage() == "en")
							InteractableText.text = "Press 'LMB' to add";
						else if (lm.GetLanguage() == "ru")
							InteractableText.text = "Нажмите 'ЛКМ' чтобы добавить";
						Transform obj = theDest.transform.GetChild(1);
						Drop();
						Destroy(obj.gameObject);

						bowl.Instance.isEggs = true;
						bowl.Instance.Interact();
					}
				else if (Input.GetMouseButtonDown(0) && pickup && theDest.transform.GetChild(1).transform.name == "Flour" && !bowl.Instance.isFlour) // �������
					{
						if (lm.GetLanguage() == "en")
							InteractableText.text = "Press 'LMB' to add";
						else if (lm.GetLanguage() == "ru")
							InteractableText.text = "Нажмите 'ЛКМ' чтобы добавить";
						Transform obj = theDest.transform.GetChild(1);
						Drop();
						Destroy(obj.gameObject);

						bowl.Instance.isFlour = true;
						bowl.Instance.Interact();
					}
			}
			// plate
			else if (hit.collider.tag == "plate")
			{
				if (pickup && theDest.transform.GetChild(1).tag == "bowl") // ���� � ����� �����
				{
					if (lm.GetLanguage() == "en")
						InteractableText.text = "Press 'LMB' to place the dough in the baking tray";
					else if (lm.GetLanguage() == "ru")
						InteractableText.text = "Нажмите 'ЛКМ' чтобы поместить тесто в противень";
					
					if (Input.GetMouseButtonDown(0))
					{
						plate.Instance.SetVisible(0);
						bowl.Instance.setVisible(-1);
					}
				}
				else if (plate.Instance.isCanBePlacedInOven)
				{
					if (lm.GetLanguage() == "en")
						InteractableText.text = "Press 'E' to put the pie in the oven";
					else if (lm.GetLanguage() == "ru")
						InteractableText.text = "Нажмите 'У' чтобы поставить пирог в духовку";
					
					if (Input.GetKeyDown(KeyCode.E))
					{
						Oven.Instance.Interact();
						hideMessage();
					}
				}


				else if (Quests.QInstance.isQuestCompleted("cookCake"))
				{
					if (lm.GetLanguage() == "en")
						InteractableText.text = "I need a trash bag to throw away it";
					else if (lm.GetLanguage() == "ru")
						InteractableText.text = "Мне нужен мусорный пакет, чтобы выбросить это";


					if (theDest.transform.childCount > 1 && (theDest.transform.GetChild(1).name == "Trash bag" || theDest.transform.GetChild(1).name == "Мусорный пакет"))
					{
						if (lm.GetLanguage() == "en")
							InteractableText.text = "Press 'LMB' to throw away";
						else if (lm.GetLanguage() == "ru")
							InteractableText.text = "Нажмите 'ЛКМ' чтобы выбросить";


						if (Input.GetMouseButtonDown(0))
							Destroy(hit.collider.gameObject);
					}
				}
				else
				{
					if (lm.GetLanguage() == "en")
						InteractableText.text = "It's empty";
					else if (lm.GetLanguage() == "ru")
						InteractableText.text = "Пусто";
				}
			}
			// recipes book
			/*else if (hit.collider.tag == "recipeBook")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to collect";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы взять";
				
				if (Input.GetMouseButtonDown(0))
					if (rcpB != null)
						rcpB.Interact();

			}*/
			// trash
			else if (hit.collider.tag == "trash")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to throw away";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы выбросить";
				

				if (Input.GetMouseButtonDown(0) && pickup)
				{
					if (SceneManager.GetActiveScene().name == "Day3")
					{
						if (Quests.QInstance.isQuestCompleted("ThrowAwayTrash"))
						{
							pickup = false;
							Quests.QInstance.setDone("trashQuest");
						}
						else
						{
							//start_dialogue
							print("I need to throw away all trash");
						}
					}
					else
					{
						pickup = false;
						Quests.QInstance.setDone("trashQuest");
					}
				}
			}
			// Hunt art
			else if (hit.collider.tag == "HuntArt")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'E' to ineract";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'У' чтобы взаимодействовать";
				
				if (Input.GetKeyDown(KeyCode.E))
					dm.StartDialogueByKey(hit.collider.tag);
			}
			// Art with friend
			else if (hit.collider.tag == "FriendArt")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'E' to ineract";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'У' чтобы взаимодействовать";

				if (Input.GetKeyDown(KeyCode.E))
					dm.StartDialogueByKey(hit.collider.tag);
			}
			// Gun
			else if (hit.collider.tag == "Gun")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to pick up";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы подобрать";
				
				if (Input.GetMouseButtonDown(0))
				{
					//PickUpTheDest(hit);
					isDialogueStarted = true;
				}
			}
			// Safe
			else if (hit.collider.tag == "Safe")
			{
				if (theDest.transform.childCount > 1 && (theDest.transform.GetChild(1).name == "Safe key" || theDest.transform.GetChild(1).name == "Ключ от сейфа"))
				{
					if (lm.GetLanguage() == "en")
						InteractableText.text = "Press 'LMB' to open";
					else if (lm.GetLanguage() == "ru")
						InteractableText.text = "Нажмите 'ЛКМ' чтобы открыть";

					if (Input.GetMouseButtonDown(0))
					{
						hit.collider.transform.GetComponentInParent<Animator>().SetBool("isOpen", true);
						theDest.transform.GetChild(1).gameObject.SetActive(false);
						playSound(sounds[1]);
						Drop();
					}
				}
				else
                {
					if (lm.GetLanguage() == "en")
						InteractableText.text = "I need to find the safe key";
					else if (lm.GetLanguage() == "ru")
						InteractableText.text = "Мне нужно найти ключ от сейфа";
                }
			}
			// Friend emd dialogue
			else if (hit.collider.tag == "Friend")
            {
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to talk";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы поговорить";
				
				if (Input.GetMouseButtonDown(0))
					dm.StartDialogueByKey("Friend");
			}
			// Trash on floor
			else if (hit.collider.tag == "trashOnFloor")
            {
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to collect";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы собрать мусор";
				
				if (theDest.transform.childCount > 1 && (theDest.transform.GetChild(1).name == "Trash bag" || theDest.transform.GetChild(1).name == "Мусорный пакет")) {
					if (Input.GetMouseButtonDown(0))
                    {
						hit.collider.GetComponent<TrashOnFloorScr>().Interact();
						trashOnFloorDestroyed++;
						if (trashOnFloorDestroyed >= 15)
							Quests.QInstance.setDone("ThrowAwayTrash");

					}
                }
            }
			// Flowers in 1 day
			else if (hit.collider.tag == "Flower")
            {
				if (theDest.transform.childCount > 1 && (theDest.transform.GetChild(1).name == "Watering can" || theDest.transform.GetChild(1).name == "Лейка"))
                {
					if (lm.GetLanguage() == "en")
						InteractableText.text = "Press 'LMB' to water";
					else if (lm.GetLanguage() == "ru")
						InteractableText.text = "Нажмите 'ЛКМ' чтобы полить";
					if (Input.GetMouseButtonDown(0))
					{
						theDest.transform.GetChild(1).GetComponent<Animator>().SetBool("isWatering", true);
						if (hit.collider.TryGetComponent(out WateringFlowers watering))
                        {
							watering.Interact();
                        }
					}

				}
            }
			// Grill
			else if (hit.collider.tag == "grill")
            {
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to get";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы взять";
				if (Input.GetMouseButtonDown(0))
                {
					PickUpTheDest2(hit);
                }
			}
			// recipe paper
			else if (hit.collider.tag == "recipeBook")
            {
				InteractableText.text = (lm.GetLanguage() == "en") ? "Press 'LMB' to view recipe" : "Нажмите 'ЛКМ', чтобы посмотреть рецепт";
				if (Input.GetMouseButtonDown(0))
					RecipePaperManager.Instance.Interact();
            }
			// names
			// trash
			if (hit.collider.name == "Trash bag")
			{
				if (pickup && isTheDest2 && theDest2.transform.GetChild(1).tag == "pie")
				{
					if (lm.GetLanguage() == "en")
						InteractableText.text = "Press 'LMB' to put the pie in the trash bag";
					else if (lm.GetLanguage() == "ru")
						InteractableText.text = "Нажмите 'ЛКМ' чтобы чтобы положить пирог в мусорный мешок";
					
					if (Input.GetMouseButtonDown(0))
					{
						GameObject obj = theDest2.transform.GetChild(1).gameObject;
						Drop();
						Destroy(obj);
						Quests.QInstance.setDone("throwAwayPie");
					}
				} 
			}
		}
		else
		{
			ItemName.text = "";
			InteractableText.text = "";
			Cursor.lockState = CursorLockMode.Locked;
			//cam.enabled = true;
			crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(7f, 7f);
		}
		if (pickup == true)
		{
			DropText.text = (lm.GetLanguage() == "en") ? "Press 'Q' to drop" : "Нажмите 'Й' чтобы бросить";

			// system of drop
			if (Input.GetKeyDown(KeyCode.Q)) // ������
			{
				if (isTheDest2 && !isPickingUp)
					Drop();
				else if (!isTheDest2 && !isPickingUp)
					Drop();
			}

			// �������� ����� ����
			else if (!isTheDest2 && theDest.transform.GetChild(1).tag == "beer")
			{
				if (lm.GetLanguage() == "en")
					InteractableText.text = "Press 'LMB' to drink";
				else if (lm.GetLanguage() == "ru")
					InteractableText.text = "Нажмите 'ЛКМ' чтобы выпить";
				if (Input.GetMouseButtonDown(0))
					theDest.transform.GetChild(1).GetComponent<BeerScr>().Interact();
			}

			if (hit.collider != null) 
			{
				// ������� ������
				if (hit.collider.name == "Cup" && !coffeeMachine.isworking && theDest.transform.GetChild(1).name == "Milk")
				{
					if (Input.GetMouseButtonDown(0))
					{
						if (mug.addedMilk)
                        {
							dm.StartDialogueByKey("AlreadyAddedMilk");
							return;
                        }

						mug.addedMilk = true; 
						// Set new color for coffee
						Renderer rend = mug.transform.GetChild(0).GetComponent<Renderer>();
						// Ensure the material is unique to this object
						rend.material = new Material(rend.material);
						// Set the shader to Standard
						rend.material.shader = Shader.Find("Standard");
						// Create the new color (normalized values)
						Color color = new Color(150f / 255f, 120f / 255f, 100f / 255f, 1f);
						// Apply the color to the material
						rend.material.SetColor("_Color", color);


						// destroy milk object
						var obj = theDest.transform.GetChild(1).gameObject;
						obj.SetActive(false);
						DropInDelay(0.1f);
						Invoke("Drop", 0.1f);
						Destroy(obj, 0.1f);
					}
				}
				// ���� ������ ���
				if (Input.GetMouseButtonDown(0))
				{
					if (hit.collider.tag == "hook")
					{
						if (theDest.transform.GetChild(1).name == "Desk")
						{
							i = theDest.transform.GetChild(1).gameObject;
							theDest.transform.GetChild(1).GetComponent<Rigidbody>().isKinematic = true;
							theDest.transform.GetChild(1).GetComponent<Rigidbody>().useGravity = false;
							theDest.transform.GetChild(1).GetComponent<BoxCollider>().enabled = true;

							hit.collider.GetComponent<Hook>().Interact();
							theDest.transform.GetChild(1).parent = null;

							items.Enqueue(i); // i
							pickup = false;
							desk_picked = true;
						} 
					}
					// �������� �������
					else if (hit.collider.tag == "salesman")
					{
						if (theDest2.transform.GetChild(1).transform.name == "Grocery basket" && groceryBasket.Instance.AllProductBought())
						{
							Quests.QInstance.setDone("buyProducts");

							if (SceneManager.GetActiveScene().name == "Day3")
								hit.collider.GetComponent<NPC>().isCanTalking = true;
							pickup = false;
						}
						else
						{
							start_dialogue("ProductsDialogue");
							//messageText.text = "I NEED TO BUY MORE PRODUCTS";
							//hideMessage();
						}
					}
					// �������� ���� ������
					else if (hit.collider.tag == "coffeeMachine")
						coffeeMachine.Interact();
					
				}
			}
			else
			{
				crosshair.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(7f, 7f);
			}
		}
		
		if (pickup == false)
		{
			DropText.text = "";
			ItemNameOnPickup.text = "";
			if (Physics.Raycast(ray, out hit, 2f, layerMask))
			{
				if (hit.collider.tag == "Item" || hit.collider.tag == "BoxForShirts" || hit.collider.tag == "BoxForDishes" || hit.collider.tag == "BoxForFlowers" || hit.collider.tag == "BoxForArts" || hit.collider.tag == "pie" || hit.collider.tag == "beer")
				{
					InteractableText.text = (lm.GetLanguage() == "en") ? "Press 'LMB' to pick up" : "Нажмите 'ЛКМ' чтобы взять";

					if (Input.GetMouseButtonDown(0)) // ���
					{
						if (!pickup && (names_theDest2.Contains(hit.collider.name)))
						{
							PickUpTheDest2(hit);
							
						}
						
						else
						{
							//������� �������
							if (hit.collider.name == "Cup" && !pickup)
							{
								if (!coffeeMachine.isworking && !isPickingUp)
								{
									PickUpTheDest(hit);
								}
								else
								{
									start_dialogue("CoffeeDialogue_cantPickup");
									//messageText.text = "� �� ���� ����� ������, ���� �������� ����-������";
									//hideMessage();
								}
							}
							else
							{
								if (!pickup && !isPickingUp)
									PickUpTheDest(hit);
							}
						}
					}
				} 
			}
		}

		// �������� �����
		if (pickup && !isTheDest2 && theDest.transform.GetChild(1).name == "Cup")
		{
			isCoffee = false;
			coffeeMachine.isworking = false;
			InteractableText.text = (lm.GetLanguage() == "en") ? "Press 'LMB' to drink" : "Нажмите 'ЛКМ' чтобы выпить";
			if (Input.GetMouseButtonDown(0))
			{
				if (mug.isCoffeeActive && mug.addedMilk)
				{
					if (pickup)
					{
						mug.Interact();
					}
				}
				else if (mug.isCoffeeActive && !mug.addedMilk)
				{
					if (!Quests.QInstance.isQuestCompleted("coffeeQuest"))
						dm.StartDialogueByKey("CoffeeDialogue_needMilk");
					//messageText.text = "I need to add milk";
					//hideMessage();
				}
				else
				{
					if (pickup)
					{
						if (Quests.QInstance.isQuestCompleted("coffeeQuest"))
							dm.StartDialogueByKey("DrunkCoffee");
						else
							dm.StartDialogueByKey("NeedMakeCoffee");
					}
					
				}
			}
		}

		if (isDialogueStarted)
        {
			dm.StartDialogueByKey("Gun");
			isDialogueStarted = false;
		}

	}
	public bool ChangedLocateItems = false;
	bool isCanPrintMessage = true;

	[Header("Arrays for day 6")]
	[SerializeField]
	private Door StorageDoor;
	[SerializeField]
	private Door StorageDoor2;
	[SerializeField]
	private List<GameObject> objectsAllowedToUnvisible;
	[SerializeField]
	private AudioSource musicPlayer;
	[SerializeField]
	private AudioClip musicClip;

	private bool isRespawnSmthg = false; // Для флешбека, определяет игрок в триггере для респавна или нет
	private string tagSomething;
	private bool isSceneActivated = false;
	private void OnTriggerEnter(Collider other)
	{
		/*if (other.gameObject.tag == "RespawnTrigger")
		{
			items.Clear();
			desk_picked = false;
		}*/

		if (other.gameObject.CompareTag("MonsterTeleport"))
		{
			Monster.Instance.TeleportToPoint();
		}

		if (other.gameObject.tag == "CreateHall")
        {
			if (StorageDoor.isOpen)
				StorageDoor.setState();
			
			if (!StorageDoor.isLocked)
				playSound(sounds[0], k: 3);

			Main.instance.GetComponent<CheckDistance>().enabled = true;
			StorageDoor.isLocked = true;

			foreach (GameObject obj in objectsAllowedToUnvisible)
            {
				obj.SetActive(false);
            }
		}
		if (other.gameObject.tag == "CreateHall2")
		{
			if (StorageDoor2.isOpen)
				StorageDoor2.setState();
			StorageDoor.isLocked = true;
		}
	}
	private void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "BoxSpawnTrigger") // ���� ����� � ������� ��� �������� ������� �� ������ ���
		{
			isBoxSpawnTrigger = true;
			if (theDest2.transform.childCount <= 1)
			{
				messageText.text = "";
				return;
            }
			if (names_theDest2.Contains(theDest2.transform.GetChild(1).gameObject.name))
				messageText.text = (lm.GetLanguage() == "en") ? "Press 'Q' to put" : "Нажмите 'Й' чтобы поставить";
				
		}
		if (other.CompareTag("MonsterNoVisible")) // ���� � ���� �������
		{
			if (!playerShaker._isShaking)
			{
				playerShaker._isShaking = true;
				playerShaker.ShakeCamera(5f, 100f);
			}
		}
		if (other.gameObject.tag == "Scene4Day")
		{
			float angle = transform.eulerAngles.y; // Угол поворота по оси Y (0-360°)

			// Определяем направление по углу
			if (angle > 315f || angle < 45f)
			{
				Debug.Log($"{Quests.QInstance.isQuestCompleted("DrinkAlcohol")} {!isSceneActivated}");
				if (Quests.QInstance.isQuestCompleted("DrinkAlcohol") && !isSceneActivated)
				{
					EventtManager.Instance.StartSceneFromDay4();
					isSceneActivated = true;
				}
			}
		}
		/*		if (other.CompareTag("grillSpawner"))
				{
					isGrillSpawner = true;
					if (pickup)
					{
						if (lm.GetLanguage() == "en")
							messageText.text = "Press 'Q' to put grill on place";
						else if (lm.GetLanguage() == "ru")
							messageText.text = "Нажмитте 'Й' чтобы поставить гриль";
						if (Input.GetKeyDown(KeyCode.Q))
						{
							GrillSpawner.instance.RespawnGrill();
						}
					}
				}*/
		if (other.CompareTag("grillSpawner") || other.CompareTag("cameraSpawner"))
		{
			isRespawnSmthg = true;
			tagSomething = other.tag;
			if (pickup)
			{
				if (lm.GetLanguage() == "en")
					messageText.text = "Press 'Q' to put";
				else if (lm.GetLanguage() == "ru")
					messageText.text = "Нажмитте 'Й' чтобы поставить";
			}
		}
	}
	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "BoxSpawnTrigger") // ���� ����� �� �������� ��� �������� ������� �� ������ ���
		{
			isBoxSpawnTrigger = false;
			messageText.text = "";
		}
		if (other.CompareTag("MonsterNoVisible")) // ���� � ���� �������
		{
			playerShaker.StopShaking();
		}
		if (other.CompareTag("grillSpawner") | other.CompareTag("cameraSpawner"))
		{
			messageText.text = "";
			isRespawnSmthg = false;
			tagSomething = "";
		}

	}
	public void PickUpTheDest(RaycastHit hit)
	{
		hit.collider.transform.parent = theDest.transform;
		StartCoroutine(ItemPick(hit, 0.3f, theDest.transform));

		//hit.collider.transform.position = theDest.GetComponent<Transform>().position;
		//hit.collider.transform.rotation = theDest.GetComponent<Transform>().rotation;
		//hit.collider.transform.rotation = Quaternion.Euler(transform.rotation.x, theDest.GetComponent<Transform>().rotation.y, theDest.GetComponent<Transform>().rotation.z);

		if (hit.collider.TryGetComponent<Outline>(out Outline outline))
        {
			outline.enabled = false;
        }

		hit.collider.GetComponent<Rigidbody>().isKinematic = true;
		hit.collider.GetComponent<Rigidbody>().useGravity = false;
		hit.collider.GetComponent<Collider>().enabled = false;
		i = hit.collider.gameObject;
		used = hit.collider.transform.gameObject; //used = i;
	}
	public void PickUpTheDest2(RaycastHit hit)
	{
		hit.collider.transform.parent = theDest2.transform;
		StartCoroutine(ItemPick(hit, 0.3f, theDest2.transform));
		//hit.collider.transform.position = theDest2.GetComponent<Transform>().position;
		//hit.collider.transform.rotation = theDest2.GetComponent<Transform>().rotation;

		isTheDest2 = true;
		hit.collider.GetComponent<Rigidbody>().isKinematic = true;
		hit.collider.GetComponent<Rigidbody>().useGravity = false;
		hit.collider.GetComponent<Collider>().enabled = false;
		i = hit.collider.gameObject;
		used = hit.collider.transform.gameObject; //used = i;
		pickup = true;
	}
	public void Drop()
	{
		if (isRespawnSmthg)
		{
			//theDest2.transform.GetChild(1).transform.GetComponent<GrillSpawner>().RespawnGrill();
			if (isTheDest2)
			{
				theDest2.transform.GetChild(1).GetComponent<RespawnSomething>().Interact(tagSomething);
				messageText.text = "";
			}
			else
			{
				theDest.transform.GetChild(1).GetComponent<RespawnSomething>().Interact(tagSomething);
				messageText.text = "";
			}

			if (theDest2.transform.GetChild(1).parent != null)
				theDest2.transform.GetChild(1).parent = null;
			else
				Debug.Log($"For object {theDest2.transform.GetChild(1)} parent is null!");

			if (theDest.transform.GetChild(1).parent != null)
				theDest.transform.GetChild(1).parent = null;
			else
				Debug.Log($"For object {theDest.transform.GetChild(1)} parent is null!");
			isTheDest2 = false;
			pickup = false;
		}

		else if (isBoxSpawnTrigger)
		{
			if (isTheDest2)
			{
				theDest2.transform.GetChild(1).GetComponent<RespawnBoxOnPlace>().RespawnBox();
				theDest2.transform.GetChild(1).parent = null;
				isTheDest2 = false;
				messageText.text = "";
			}
			else
            {
				DropFromHand1(theDest);
			}
		}

		else if (isTheDest2)
		{
			DropFromHand2(theDest2);
		}
		else
		{
			DropFromHand1(theDest);
		}

		//isTheDest2 = false;
		pickup = false;
		picked = true;
	}

	private void DropFromHand1(GameObject hand)
    {
		items.Enqueue(theDest.transform.GetChild(1).gameObject); // i
		if (hand.transform.GetChild(1).TryGetComponent<Outline>(out Outline outline))
        {
			outline.enabled = true;
        }
			
		hand.transform.GetChild(1).transform.position = dropPoint.position;
		hand.transform.GetChild(1).transform.rotation = Quaternion.Euler(0, 0, 0);
		hand.transform.GetChild(1).GetComponent<Rigidbody>().isKinematic = false;
		hand.transform.GetChild(1).GetComponent<Rigidbody>().useGravity = true;
		hand.transform.GetChild(1).GetComponent<Collider>().enabled = true;
		hand.transform.GetChild(1).GetComponent<Rigidbody>().AddForce(transform.forward * 1f, ForceMode.Impulse);
		hand.transform.GetChild(1).parent = null;
	}
	private void DropFromHand2(GameObject hand)
	{
		hand.transform.GetChild(1).transform.position = dropPoint.position;
		if (hand.transform.GetChild(1).TryGetComponent<Outline>(out Outline outline))
		{
			outline.enabled = true;
		}
		hand.transform.GetChild(1).transform.rotation = dropPoint.rotation;
		hand.transform.GetChild(1).GetComponent<Rigidbody>().isKinematic = false;
		hand.transform.GetChild(1).GetComponent<Rigidbody>().useGravity = true;
		hand.transform.GetChild(1).GetComponent<Collider>().enabled = true;
		hand.transform.GetChild(1).GetComponent<Rigidbody>().AddForce(transform.forward * 1f, ForceMode.Impulse);
		hand.transform.GetChild(1).parent = null;
		isTheDest2 = false;
	}

	public void hideMessage()
	{
		Invoke("hideMessage2", 5f);
	}
	public void hideMessage2()
	{
		messageText.text = "";
	}
	public GameObject return_i()
	{
		return i;
	}
	public void start_dialogue(string key)
	{
		dm.StartDialogueByKey(key);
		//dialogue[index].StartDialogue();
	}
	public void end_dialogue()
	{
		dm.EndDialogueByKey();
		//dialogue[index].EndDialogue();
	}
	private IEnumerator ItemPick(RaycastHit hit, float dur, Transform hand)
    {
		float t = 0f;
		isPickingUp = true;
		while (t < 1f)
        {
			t += Time.deltaTime / dur;
			hit.collider.transform.position = Vector3.Lerp(hit.collider.transform.position, hand.transform.position, t);
			hit.collider.transform.rotation = Quaternion.Slerp(hit.collider.transform.rotation, hand.transform.rotation, t);
			yield return null;
		}
		isPickingUp = false;
		pickup = true;
	}

	private IEnumerator DropInDelay(float delay)
    {
		yield return new WaitForSeconds(delay);

		Drop();
    }
}
