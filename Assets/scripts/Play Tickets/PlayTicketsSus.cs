using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class PlayTicketsSus : MonoBehaviour
{
    [SerializeField] private bool InProgress, CheckingTime;
    [SerializeField] public DateTime TimerStart;
    [SerializeField] public DateTime TimerEnd;
    [SerializeField] public DateTime FullTickTime;

    [SerializeField] private int PlayTickets;
    [SerializeField] private int PlayTicketsMax;
    public int TicketCost;
    private TimeSpan timeLeft;
    [SerializeField] private double totalSecondsLeft;

    [Header("FullTickets")]
    public int TotalTick, TotalSec;
    public float TimesLeft, Timing;
    [SerializeField] private Button FullTicketsButton, Add1TicketButton;
    [SerializeField] private TextMeshProUGUI FullTickPrice, Add1TickPrice;

    [Header("GemsSec")]
    [SerializeField] private int TickGemsCost;
    [SerializeField] private TextMeshProUGUI GemsText;
    private int Gems;

    [Header("EnergyChargeTime")]
    [SerializeField] private int Days;
    [SerializeField] private int Hours;
    [SerializeField] private int Minutes;
    [SerializeField] private int Seconds;

    [Header("UI")]
    [SerializeField] private Button FullTickButton, Ad1TickFree;
    [SerializeField] private Button PlayButton;
    [SerializeField] private TextMeshProUGUI TicketsText;
    [SerializeField] private TextMeshProUGUI ChargeTimeLeft, TicketsInText;
    [SerializeField] private TextMeshProUGUI StartTimerText;
    [SerializeField] private TextMeshProUGUI FinishTimerText;
    [SerializeField] private TextMeshProUGUI FullTimerText;
    private float Tim;

    [Header("TicketsPanel")]
    [SerializeField] private GameObject TicketsPanel;
    [SerializeField] private TextMeshProUGUI NoticeText;
    private DailyQuestSys DailyQuest;

    #region Unity methods

    private void Start()
    {
        if(string.IsNullOrEmpty(PlayerPrefs.GetString("PlayTicksTime")))
            PlayerPrefs.SetString("PlayTicksTime", DateTime.Now.ToString());
        FullTicketsButton.onClick.AddListener(FullTick);
        Add1TicketButton.onClick.AddListener(Add1Tick);
        CheckingTime = true;
        CheckTime();
        InitializeWindow();
        PlayButton.onClick.AddListener(PlayTick);
        Gems = PlayerPrefs.GetInt("NumberOfGems", 0);
        Add1TickPrice.text = TickGemsCost.ToString();
    }

    private void Update()
    {
        TicketsText.text = PlayTickets.ToString();
        int TickLeft = PlayTicketsMax - PlayTickets;
        FullTickPrice.text = TickLeft.ToString();
        GemsText.text = Gems.ToString();

        if (PlayTickets >= PlayTicketsMax)
        {
            PlayTickets = PlayTicketsMax;
            PlayerPrefs.SetInt("PlayTick", PlayTicketsMax);
            TicketsInText.text = "Full";
            FullTicketsButton.interactable = false;
            Add1TicketButton.interactable = false;
        }
        else
        {
            TicketsInText.text = "Next Ticket In :";
            FullTicketsButton.interactable = true;
            Add1TicketButton.interactable = true;
            if (!CheckingTime)
            {
                StartCoroutine(DisplayTimer());
            }
      
        }
        PlayButton.onClick.AddListener(PlayTick);

    }

    #endregion

    #region UI

    private void InitializeWindow()
    {
        if (InProgress)
        {
            StartTimerText.text = "Start Time: /n" + TimerStart;
            FinishTimerText.text = "End Time: /n" + TimerEnd;
            FullTimerText.text = FullTickTime.ToString();
        }
        else
        {
            StartTimerText.text = "Start Time:";
            FinishTimerText.text = "End Time:";
        }

    }

    private IEnumerator DisplayTimer()
    {
        DateTime start = DateTime.Now;
        timeLeft = TimerEnd - start;
        totalSecondsLeft = timeLeft.TotalSeconds;

        string text;

        if(PlayTickets < PlayTicketsMax)
        {
            InProgress = true;
            text = "";
            if(totalSecondsLeft > 1)
            {
                if(timeLeft.Days != 0)
                {
                    text += timeLeft.Days + "d ";
                    text += timeLeft.Hours + "h";
                    yield return new WaitForSeconds(timeLeft.Minutes * 60);
                }
                else if (timeLeft.Hours != 0)
                {
                    text += timeLeft.Hours + "h ";
                    text += timeLeft.Minutes + "m";
                    yield return new WaitForSeconds(timeLeft.Seconds);
                }
                else if (timeLeft.Minutes != 0)
                {
                    TimeSpan ts = TimeSpan.FromSeconds(totalSecondsLeft);
                    text += ts.Minutes + "m ";
                    text += ts.Seconds + "s";
                }
                else
                {
                    text += Mathf.FloorToInt((float) totalSecondsLeft) + "s";
                }

                ChargeTimeLeft.text = text;

                totalSecondsLeft -= Time.deltaTime;
                yield return null;
            }
            else
            {
                PlayerPrefs.SetString("PlayTicksTime", DateTime.Now.ToString());
                PlayTickets++;
                TicketsText.text = PlayTickets.ToString();
                PlayerPrefs.SetInt("PlayTick", PlayTickets);
                FullTickTimer();
                
                StartTimer();
                StartCoroutine(Timer());
             
            }

            yield return null;
        }

        else
        {
            InProgress = false;
            TimerEnd = DateTime.Now;
        }
    }

    private void CheckTime()
    {
        if (CheckingTime)
        {
            DateTime currentTime = DateTime.Now;
            DateTime TickTime = DateTime.Parse(PlayerPrefs.GetString("PlayTicksTime", currentTime.ToString()));
            TimeSpan time = new TimeSpan(Days, Hours, Minutes, Seconds);
            double TickTim = time.TotalSeconds;
            TotalSec = (int)TickTim;
            bool RestTime = false;

           
            
          

            //-----Adding Tickets----------

            double TotalTime = (currentTime - TickTime).TotalSeconds / TickTim;
            Timing = (float)TotalTime;
            
            int Ticks = 0;
            Ticks = (int)TotalTime;
            int TickAdd = PlayTicketsMax - PlayTickets;

            if (TickAdd >= Ticks)
            {
                PlayTickets += Ticks;
                PlayerPrefs.SetInt("PlayTick", PlayTickets);
                TotalTick = (int)Ticks;
                RestTime = true;
            }
            else
            {
                PlayTickets = PlayTicketsMax;
                
            }



            //-----------Calculing the rest time for FullTickets------------


            float AddingTime = (Timing - Ticks);
            int LeftTim = (int)Mathf.Floor(AddingTime * TotalSec) + 1;
            if (RestTime)
            {
                int TickLeft = PlayTickets + 1;
                TimeSpan TimeAft = new TimeSpan(TickLeft * Days, TickLeft * Hours, TickLeft * Minutes, TickLeft * Seconds);
                TimeSpan TimeBef = new TimeSpan(PlayTickets * Days, PlayTickets * Hours, PlayTickets * Minutes, PlayTickets * Seconds);

                DateTime AftTime = TickTime.Add(TimeAft);
                DateTime BefTime = TickTime.Add(TimeBef);
                double Total2 = (AftTime - BefTime).TotalSeconds;

                int SecTime = 0;
                SecTime = (int)Total2;
                TimeSpan AddSec = new TimeSpan(0, 0, 0, LeftTim);
                TimerEnd = DateTime.Now.Add(AddSec);
                RestTime = false;
            }
            



            FullTickTimer();
            PlayerPrefs.SetString("PlayTicksTime", DateTime.Now.ToString());
            CheckingTime = false;
        }
       

    }

    
    #endregion

    #region Timed event

    private void StartTimer()
    {
        TimerStart = DateTime.Now;
        TimeSpan time = new TimeSpan(Days, Hours, Minutes, Seconds);
        TimerEnd = TimerStart.Add(time);
      
    }

    private void FullTickTimer()
    {
        int TickLeft = PlayTicketsMax - PlayTickets;
        TimeSpan time = new TimeSpan(TickLeft * Days, TickLeft * Hours, TickLeft * Minutes, TickLeft * Seconds);
        FullTickTime = DateTime.Now.Add(time);
        PlayerPrefs.SetString("FullPlayTickTime", FullTickTime.ToString());
    }

    private IEnumerator Timer()
    {
        DateTime start = DateTime.Now;
        double secondsToFinished = (TimerEnd - start).TotalSeconds;
        yield return new WaitForSeconds(Convert.ToSingle(secondsToFinished));
    }

    //------Add 1 Ticket--------------


    private void Add1Tick()
    {
        PlayTickets++;
        PlayerPrefs.SetInt("PlayTickets", PlayTickets);
        Gems -= TickGemsCost;
        PlayerPrefs.SetInt("NumberOfGems", Gems);
        GemsText.text = Gems.ToString();

    }


    //----------Full Tickets Section------------

    private void FullTick()
    {
        TimerEnd = DateTime.Now;
        PlayTickets = PlayTicketsMax;
        PlayerPrefs.SetInt("PlayTick", PlayTickets);
        PlayerPrefs.SetString("PlayTicksTime", DateTime.Now.ToString());

        //-----Calculing Price-----------
        int TickLeft = PlayTicketsMax - PlayTickets;
        Gems -= TickGemsCost * TickLeft;
        PlayerPrefs.SetInt("NumberOfGems", Gems);
        GemsText.text = Gems.ToString();

    }

    //------Play Ticke-------------

    private void PlayTick()
    {
        if (PlayTickets >= TicketCost)
        {
            PlayTickets-= TicketCost;
            PlayerPrefs.SetInt("PlayTicks", PlayTickets);
            PlayerPrefs.SetString("PlayTicksTime", DateTime.Now.ToString());
        }
        else
        {
            TicketsPanel.SetActive(true);
            NoticeText.gameObject.SetActive(true);
            NoticeText.text = "Insufissante Energy";
        }

    }


    #endregion
}
