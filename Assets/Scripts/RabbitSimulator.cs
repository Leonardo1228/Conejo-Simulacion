
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RabbitSimulator : MonoBehaviour
{
    //Variables de la simulacion
    [Header("Tiempo")]
    public float Day;//<-Dia en que ocurre la simulacion
    public int MaxDays;//<-Limite maximo de dias
    public float Timer;//<-Variable pawn para el DeltaTime
    public float DayDuration;//<-Tiempo de duracion de un dia
    public int InitialRabbits;//<-Numero inicial de conejos en la simulacion

    //Variables de Prefab conejo de la simulacion (Lista, y variable Data)
    [Header("Prefabs")]
    public GameObject RabbitPrefab;//<-Variable publica para arrastra el 2D sprite prefab
    private List<RabbitData> Rabbits = new List<RabbitData>();//<-Lista donde se almacena el numero de conejos en general
    private List<GameObject> RabbitObjects = new List<GameObject>();//<-Para el proceso de spawnear nuevos conejos


    void Start()
    {
        //Simulacion proceso aqui al comenzar la escena
        Initialize();
        Debug.Log("Dia: " + Day + " / Conejos en total por dia: " + Rabbits.Count);
        DrawView();

    }

    void Update()
    {
        //Time medido en tiempo real del numero maximo de dias de la simulacion
        if (Day >= MaxDays)
        {
            return;
            
        }

        Timer += Time.deltaTime;
        if (Timer >= DayDuration)
        {
            Timer = 0;
            Simulate();
            DrawView();
        }
    }
    void Simulate()
    {
        //Formula de numero de conejos por dia (5 cada dia, y 2 dos casados)
        Day++;
        for(int i = 0; i < 5; i++)
        {
            Rabbits.Add(new RabbitData());
        }
        int RabbitsLoss = Mathf.Min(2, Rabbits.Count);
        for(int i = 0; i < RabbitsLoss; i++)
        {
            Rabbits.RemoveAt(Rabbits.Count - 1);
        }
        Debug.Log("Dia: " + Day + " / Conejos en total por dia: " + Rabbits.Count);


    }
    void Initialize()
    {
        //Variable de conejos iniciales que aparecen en la escena
        Day = 0;
        for(int i = 0; i < InitialRabbits; i++)
        {
            Rabbits.Add(new RabbitData());
        }

    }
    void DrawView()
    {
        //Logica de aparicion aleatoria de los conejos en Void Simulate
        while(RabbitObjects.Count < Rabbits.Count)
        {
            Vector2 pos = new Vector2(
                Random.Range(-8f, 8f),
                Random.Range(-4f, 4f));
            GameObject newRabbit = Instantiate(RabbitPrefab, pos, Quaternion.identity);
            RabbitObjects.Add(newRabbit);
        }
        while(RabbitObjects.Count > Rabbits.Count)
        {
            GameObject Last = RabbitObjects[RabbitObjects.Count - 1];
            RabbitObjects.RemoveAt(RabbitObjects.Count - 1);
            Destroy(Last);
        }
        
    }

    public class RabbitData
    {

    }
}
