using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using KModkit;
using Rnd = UnityEngine.Random;

public class template : MonoBehaviour
{
    //public KMBombInfo Bomb;
    public KMAudio Audio;
    public AudioClip pressSound;
    public GameObject[] Buttons;
    public GameObject[] people;
    public GameObject[] pair;
    
    static int ModuleIdCounter = 1;
    int ModuleId;
    private bool ModuleSolved;

    private int stage = 0;
    
    private string[] names =
    {
        "_Play_", 
        "Megum",
        "rand06",
        "1254",
        "BorisP",
        "Ufoencounter"
    };

    public Texture[] toonsTexture;
    public TextMesh currentNames;
    public TextMesh stageCounter;
    public Texture[] creatorsTexture;
    public Texture[] twistedTexture;
    public Texture[] doodlesTexture;

    private sbyte[][] data =
    {
        new sbyte[]
        {
            0,0,0,0,5,2,0,-1,2,4,-4,0,0,3,2,1,-1,0,4,5,4,1,3,0,4,0,2,-5,3,0,2,0,3,4,-3,0,2,0,0,0,0,0,0,0,0,0,
            0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,
            0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,5,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,
            0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,3,0,-2,3,-4,-4,0,0,4,1,1,-5,0,5,5,3,
            3,5,0,3,0,4,-5,3,0,2,0,-3,5,-4,0,-1,0,2,3,-3,-5,0,0,2,2,2,2,0,3,2,2,3,3,0,2,0,3,-4,4,0,2,-5,2,4,1,0,
            1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,-1,3,0,0,3,2,1,3,0,2,1,3,2,1,0,1,0,1,
            -3,2,-9,1,0,1,1,2,0,2,1,-1,0,0,3,1,1,-2,-9,3,3,4,2,2,0,2,0,2,-5,1,0,5,0,-2,3,-2,0,-2,-3,0,0,2,-4,-4,
            -1,0,1,2,2,-2,-5,0,3,0,-3,-5,-2,0,1,0,-1,-1,-5,0,-3,0,0,-1,-3,-3,4,0,2,1,1,-3,-4,0,5,0,1,-4,-2,0,1,0,3,
            -5,3,0,-5,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,
            0,0,3,3,1,0,3,4,5,2,-1,0,-2,0,4,5,2,0,3,0,-3,2,-1,0,4,-9,-2,0,-1,2,-3,1,3,0,-3,0,2,-5,1,0,1,0,2,1,-1,0,
            -2,-3,0,-1,2,-3,1,3,0,-3,0,2,-5,1,0,1,0,1,1,-1,0,-2,0,-4,-3,-3,2,-4,0,4,0,-4,-2,2,0,2,0,3,-1,2,0,-4,0,0,
            0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,4,3,2,4,0,5,0,1,-5,-2,0,3,0,3,2,-2,0,2,3,3,4,0,-1,0,-9,-5,3,0,4,0,1,2,
            -1,0,1,1,2,0,-2,0,3,-1,-1,0,2,0,1,2,-3,0,5,1,0,1,0,3,-5,4,0,-1,0,2,3,1,0,3,0,2,0,1,-5,1,0,1,0,2,3,-2,0,-5,
            0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,-4,3,0,2,0,3,1,-5,0,-5,0,0,0,0,0,0,0,0,0,0,0,-5,2,0,1,0,3,4,1,0,4,-5,0,-2,0,
            4,-5,-3,0,-4,0,2,0,2,3,4,0,3,0,0,0,0,0,0,0,0,1,2,-2,0,-1,0,0,0,0,0,1,-3,0,-2,1,0,-4,0,-5,0
        },
        new sbyte[]
        {
            3,1,-1,0,-1,0,0,2,-2,-4,-2,1,-1,-1,0,0,1,1,-2,-2,-1,0,-3,-1,-1,-1,1,-2,5,0,0,0,0,1,4,0,2,0,1,-1,0,0,-5,0,0,0,0,0,
            -2,1,1,3,0,1,0,0,1,-2,-1,-2,0,0,1,0,-1,0,3,0,0,0,-1,0,0,0,0,0,0,0,1,0,2,0,0,-2,0,0,0,1,-3,-3,0,0,-1,-1,0,0,0,-1,0,
            -2,0,1,0,0,0,-4,0,0,1,-2,1,0,0,-1,0,-3,0,0,0,2,-2,2,0,-1,0,0,0,0,1,0,0,1,1,0,0,0,0,1,2,1,0,4,1,0,0,0,1,0,0,0,0,0,0,
            1,0,0,1,-2,1,-2,-2,0,1,0,-2,-1,-1,2,-1,0,0,-4,-1,0,0,2,1,0,-1,-2,0,1,-3,1,-2,-2,-1,0,0,-1,0,3,-2,1,-2,1,0,-1,-3,0,0,
            0,1,3,-1,0,1,0,-1,2,0,0,0,1,1,0,2,1,-2,2,0,-1,-2,2,0,2,1,-1,-2,-2,1,-1,0,-2,-2,-3,0,0,-2,0,0,-1,0,-2,2,-1,1,0,-2,-2,
            1,1,0,0,1,-1,3,-1,1,1,0,2,0,-3,0,0,0,2,1,-2,-1,0,0,1,2,2,2,0,0,0,4,0,0,1,0,1,0,-2,0,-9,0,0,-2,-2,-3,0,-1,0,0,1,0,-2,
            0,0,0,-9,-1,0,0,0,0,0,-2,0,1,0,0,0,-5,0,0,0,-1,0,1,1,-2,1,0,1,0,-1,0,-2,0,0,-2,-2,0,0,1,0,0,-2,0,-1,0,0,0,-2,0,0,0,0,
            -3,-3,1,0,0,1,0,-1,-2,0,0,1,0,-2,0,0,-1,0,0,2,0,-1,0,0,-2,1,0,1,0,0,0,3,1,-1,0,0,-2,3,1,1,-1,1,1,0,0,0,0,0,0,0,0,0,-1,
            -2,0,0,0,0,1,-2,0,0,0,0,0,0,0,0,1,1,0,0,0,2,0,4,2,0,-1,0,0,0,1,0,0,2,-3,1,0,0,0,-2,0,0,0,1,-9,1,0,-1,2,0,0,0,0,0,1,0,
            -1,0,0,0,0,0,0,0,0,0,2,2,-2,0,1,0,0,2,-1,-2,3,0,0,0,0,0,0,2,1,0,1,0,0,1,2,0,1,1,0,2,0,3,0,3,1,0,-2,-1,-1,0,0,-1,0,0,
            -1,1,0,0,2,0,0,0,3,4,0,-3,0,0,0,0,-1,0,1,0,0,-1,-2,-1,-3,-1,0,-1,0,1,1,0,0,0,1,2,-1,0,-3,0,-9,0,0,0,0,0,-1,0,0,0,2,2,
            -3,1,1,0,2,-2,1,0,1,0,-2,1,2,0,4,-1,0,0,1,0,0,-1,1,0,0,0,0,0,0,0,0,-3,0,0,-2,0,0,-1,0,0,0,0,0,0,0,1,0,0,-1,0,0,0,-1,0,
            -1,0,0,0,-3,-4,0,0,0,0,4,2,0,0,-1,2,-2,1,0,0,0,-2,1,0,0,1,1,0,2,1,0,-3,0,-2,0,0,-3,0,-2,0,1,1,-3,0,1,2,3,0,0,-4,-5,0,0,
            0,0,1,1,3,0,2,0,-2,0,3,0,2,0,0,0,0,0,-1,0,0,0,-2,0,0,0,0,0
        },
        new sbyte[]
        {
            0,0,4,-3,2,3,0,0,1,-3,1,0,0,0,0,1,-1,1,0,5,1,0,4,0,-3,0,0,-2,5,1,2,0,0,0,3,0,0,0,0,-5,0,0,-5,0,0,-1,0,0,0,0,0,0,-1,0,
            -1,1,1,0,0,0,-1,1,1,-4,3,-3,2,0,1,1,0,0,0,0,-5,0,1,1,0,1,-1,0,0,0,0,0,0,0,1,0,1,1,0,0,0,0,1,0,0,1,0,1,0,0,0,0,0,0,
            -1,5,0,0,0,2,0,1,0,0,2,0,0,0,0,0,1,4,0,4,0,0,0,0,0,0,5,1,0,0,2,0,0,1,-5,-3,-4,-2,-5,-5,-5,-4,-3,-5,-1,-4,-3,-4,-5,-5,
            -4,0,-4,-2,-4,-4,-5,-5,-4,-4,-3,-5,-3,-5,-4,-4,-2,1,0,0,5,-2,0,0,0,1,0,0,-1,0,4,4,2,1,3,0,2,0,0,-2,0,4,0,0,0,4,-1,0,0,
            0,3,1,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,0,1,-1,1,1,0,-5,3,1,3,0,0,0,1,-1,0,0,0,0,0,0,0,1,0,1,0,0,0,0,0,1,0,0,0,0,0,0,0,0,
            0,0,2,-2,0,0,0,0,0,2,0,2,0,0,0,0,0,0,0,0,0,0,0,0,-9,0,0,0,0,0,0,0,-2,0,0,0,1,0,0,0,-9,0,4,5,0,3,0,-2,0,0,0,2,1,5,0,1,
            0,0,0,1,2,0,-1,-1,0,0,-4,0,-1,-5,-2,0,-1,0,-1,-1,-1,-4,0,-2,-4,0,-4,-2,-4,0,-1,0,0,1,0,0,-1,0,1,-4,0,0,0,0,0,0,0,-2,0,0,
            0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0,0,0,-2,0,0,0,0,0,0,0,0,0,-1,
            0,-1,1,3,0,1,0,0,0,0,5,1,1,0,0,0,0,0,0,0,-9,3,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,0,3,0,0,0,
            0,0,0,0,0,-1,0,0,0,0,0,-1,0,-1,-2,-1,-3,-4,0,-3,-3,0,0,-2,0,0,0,0,0,0,3,0,0,0,0,0,2,0,0,0,0,0,2,3,-1,0,-1,0,3,0,0,-2,-3,1,
            -1,0,1,0,-1,0,0,1,0,2,0,4,2,-9,1,3,1,3,0,0,0,-3,0,0,1,4,0,0,3,0,-3,1,4,5,0,0,0,-1,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,
            0,-5,0,1,0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,-2,0,-1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,-3,1,0,0,0,0,1,0,0,4,-3,0,-2,
            -5,-3,-3,-4,0,-4,0,0,0,2,3,-4,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0,0,-5,0,0,0,0,0
        },
        new sbyte[]
        {
            -1,-2,3,-3,-1,2,-2,0,0,4,0,-1,0,-1,1,0,-2,0,0,1,1,1,5,0,-5,-3,0,-5,3,0,1,-5,1,-3,4,1,-1,3,-1,-4,0,0,-5,-1,0,4,0,
            -2,0,1,1,1,2,-1,0,1,-2,2,0,-1,-4,-2,-1,-5,2,0,2,-5,3,-2,-1,-4,0,0,-3,0,0,1,-1,1,2,0,-2,-1,0,1,0,0,4,0,1,0,1,-1,0,
            -2,-1,4,-5,-1,0,0,-5,1,-1,0,-2,0,2,2,-1,1,1,0,-1,-2,1,-1,-3,1,0,1,0,-4,1,4,2,3,1,0,-3,-3,-5,-1,0,0,-5,0,-4,3,-4,3,
            -2,-2,-2,-4,-2,-2,-1,-3,-2,-1,1,-2,0,-3,-2,-2,-3,-2,-3,-5,-1,-2,-5,-3,-1,-2,-2,-5,3,5,0,0,-3,1,0,0,4,1,0,0,0,1,1,0,
            -1,1,5,1,1,3,0,1,0,-2,0,-5,0,0,1,-5,1,0,2,-4,0,-1,5,0,0,2,0,0,2,2,0,-1,0,-1,1,0,1,1,0,2,-2,2,-5,1,0,0,-5,0,0,4,-5,0,
            1,2,-1,-1,1,1,0,1,0,0,3,2,0,0,0,0,0,0,-2,1,-5,0,0,1,-5,0,0,0,-4,1,0,-2,0,2,-1,-2,2,0,4,0,3,0,0,1,0,3,-2,-3,1,-5,1,-9,
            -2,-5,-4,-1,1,-4,3,-3,0,0,-1,0,2,-1,1,-9,1,1,0,0,0,0,-3,-2,0,-5,0,0,4,-5,1,0,0,-4,0,0,0,-1,0,1,0,-2,-1,-2,-4,0,-1,0,
            -2,-4,-2,0,-5,-4,0,-4,-5,-5,1,-4,-4,-3,0,2,3,1,0,0,-1,2,-4,-2,0,0,0,3,-2,0,-5,2,0,1,-5,0,1,0,-5,-1,0,0,1,0,1,0,0,3,-1,
            1,0,0,0,-2,1,-5,0,1,-2,-5,0,-2,-1,-4,1,-1,0,-1,0,-1,-1,-2,0,-1,0,0,1,-3,-1,-5,-1,-1,-1,-5,0,-1,-1,-3,-1,1,0,0,0,-4,3,4,1,
            -1,0,0,-2,1,4,0,2,0,-5,0,-3,0,-3,2,-9,4,1,1,1,1,1,1,3,1,-2,1,-5,1,1,1,-5,1,1,1,-5,1,0,3,0,0,0,0,0,0,0,-2,0,-5,0,0,0,-5,
            0,0,0,-5,0,0,0,0,-1,2,0,0,0,-2,3,-5,0,-2,-1,-5,-1,-2,-3,1,1,0,0,0,1,0,0,0,-1,2,-5,-1,3,3,-5,1,0,0,-4,0,1,0,0,4,-2,5,-2,0,
            -5,-3,0,0,-5,1,1,2,-5,-1,-1,1,-1,0,-2,-1,-9,-5,0,0,1,-5,0,0,1,-2,2,4,1,0,0,-2,0,-5,-1,0,4,-5,0,0,-1,-5,4,0,0,0,-2,1,-5,-2,0,
            1,-5,0,0,0,-4,0,1,1,-2,0,-5,0,0,0,-5,0,0,3,-5,0,-1,-2,4,-5,3,2,0,-5,1,0,-1,-5,0,-2,0,-5,1,0,-4,-5,1,3,-5,-5,-3,-2,-5,-2,-2,-2,-5,
            -2,-2,-4,-4,-1,-5,0,0,-1,-5,0,-3,-5,-5,1,-5,-5,-5,-5,-5,-5,-5,-5,-5,0,2,-5,1,4,-2,-4,2,1,-5,1,1,-1,-4,0,-5,-1,-3,3,-4,0,-5,-5,-5,-5,
            -5,1,1,-4,0,-5,-4,-1,-4,-2,1
        },
        new sbyte[]
        {
            0,-1,0,0,2,0,0,-1,3,5,-1,0,0,2,0,0,1,0,-2,5,0,-1,-2,0,-2,-1,-2,-3,5,0,-3,0,-4,3,0,3,0,5,0,0,0,0,-5,0,0,0,0,0,-2,0,0,0,0,3,0,0,0,0,0,
            0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,-2,0,0,1,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,3,0,0,5,0,0,0,5,0,0,0,0,0,0,-5,0,0,0,0,0,0,0,3,0,0,0,0,0,0,
            5,3,-3,0,0,0,-5,0,0,0,0,0,0,-5,0,0,5,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,-5,0,5,0,0,0,4,5,3,5,0,-3,0,0,4,0,0,3,5,5,4,5,5,
            5,0,-4,5,-2,0,4,0,4,0,5,5,-1,0,0,0,0,0,-5,0,0,5,0,0,0,0,0,0,0,0,0,0,0,0,0,0,-5,3,0,0,-5,5,4,1,0,0,0,0,0,0,-2,0,0,0,0,0,0,0,0,0,0,0,0,0,4,0,0,
            0,0,0,0,0,0,0,0,0,3,0,0,0,0,4,0,0,5,5,5,0,4,5,4,0,-5,5,0,-3,0,-9,0,0,4,4,3,0,0,-5,-5,0,0,-1,0,0,0,-9,-3,-4,0,3,0,0,-5,0,0,0,0,0,5,0,-3,3,-3,0,
            0,5,0,0,-4,0,0,-4,-5,0,0,-4,-5,0,0,0,0,0,-5,-3,0,0,-3,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,
            0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,-3,0,0,0,0,0,0,0,0,0,0,0,0,0,0,4,0,-3,0,4,3,0,0,-5,3,0,5,4,0,-1,0,0,0,0,0,0,-9,0,0,0,0,0,0,0,0,0,0,
            0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,-3,0,0,0,0,0,0,0,0,-5,3,0,0,4,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,
            -4,0,3,3,0,-5,-3,0,-3,0,0,0,-5,5,0,0,0,0,4,0,0,0,-5,0,-9,5,4,0,0,0,0,0,-3,5,2,5,5,0,-5,5,0,-3,0,0,5,0,-2,0,-5,0,5,0,0,0,0,0,0,0,0,0,0,0,5,0,0,0,0,
            -5,0,0,-5,0,0,-4,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,-5,-5,-5,-5,-5,-5,-5,5,0,-5,-5,-5,-5,-4,0,0,0,0,5,-4,0,0,0,-5,0,0,0,0,0,0,0,0,0,-3,0,0,-5,5,
            0,0,4,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,-2,-3,0,0,0,0,0,0,0,0,5,0,0,0,0,0,0,4,0,2
        },
        new sbyte[]
        {
            3,3,-4,2,5,5,1,-3,-4,-5,3,5,-5,-2,-4,-5,1,2,-4,2,2,3,0,3,-5,5,2,-1,4,5,-5,4,2,0,3,5,-4,3,-4,1,5,1,5,0,-1,
            5,-5,1,-5,3,4,-5,2,5,0,2,-4,-2,3,-1,-5,5,4,-3,3,0,3,1,1,2,0,3,-1,-5,5,5,3,-5,1,-3,2,4,-4,0,3,4,-5,0,5,2,-2,
            -3,-2,-1,-5,-5,5,4,-5,0,2,3,1,0,-4,0,2,3,5,5,4,-5,-3,0,-5,2,4,0,-1,-2,-5,2,0,-3,-4,3,1,5,3,-5,5,2,1,-2,3,-4,
            -3,-1,-5,1,4,-4,5,0,3,4,0,5,-4,-3,-5,-1,4,-5,-2,-4,1,5,0,0,2,4,-5,5,-2,-5,-4,2,-5,3,5,0,1,5,0,5,5,5,5,5,5,5,5,5,5,
            -5,5,5,5,5,5,5,5,5,-5,5,5,5,5,5,5,5,5,5,5,5,5,4,0,2,5,-5,5,1,-2,3,-5,-1,0,4,0,1,2,0,0,-5,5,0,0,0,0,0,0,0,0,0,0,0,0,1,4,
            -1,5,-5,0,5,-5,0,3,1,4,0,-2,1,-4,-5,5,5,-2,5,4,4,-5,-4,-5,0,-5,3,0,0,0,0,0,0,0,-5,0,0,0,0,0,0,0,0,-5,5,0,0,0,
            -9,0,0,0,0,0,0,0,0,0,0,0,0,0,-5,0,-9,0,0,0,0,0,0,-5,5,0,0,0,0,5,0,0,0,0,0,0,-5,3,-1,-3,5,-5,-2,0,2,5,5,0,-4,-3,-5,5,4,
            -2,4,5,5,5,0,-2,-4,1,1,-5,5,-5,-4,-5,-5,-5,-5,-5,-5,-5,3,4,-5,5,-5,1,-5,2,-5,-5,-5,-5,-5,-5,-5,4,0,3,-5,-2,5,5,5,1,-1,-4,-5,-5,5,2,
            -3,5,5,0,2,3,-1,-3,-4,0,0,0,-5,0,0,0,0,0,0,0,0,-5,5,0,0,0,0,0,0,0,0,0,0,0,-1,-5,0,3,2,4,0,-4,1,-2,-5,5,-3,-5,5,-5,1,-2,-4,-3,1,0,3,
            -9,0,0,0,0,0,0,0,0,-5,5,0,0,0,0,0,0,0,0,0,0,0,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,0,0,0,0,0,0,0,-5,5,0,0,
            0,0,0,0,0,0,0,0,0,5,4,1,1,0,-2,-5,5,2,-2,4,0,3,-2,0,-1,-4,-5,-5,3,3,0,-2,-4,-5,5,0,-3,2,0,-2,-1,4,0,-2,0,1,5,5,-4,-5,-5,5,-9,-5,5,-1,0,
            5,1,-2,1,-3,5,5,0,-3,-5,5,5,1,-3,-4,0,2,-5,1,3,2,0,-4,-2,-5,5,1,-4,0,1,3,0,-3,-1,-4,-2,-3,2,-5,5,-1,-3,0,5,-2,0,4,-2,-4,-4,-4,-5,5,0,0,0,
            0,0,0,0,0,0,0,0,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,-5,5,5,5,5,5,5,5,5,5,5,5,-2,5,2,-3,-4,-5,0,5,1,4,-3,-3,-3,-3,-3,-3,-3,-3,-3,4,0,5,5,-2,-4,
            -5,-2,-4,5,4,1,3,-2,-5,5,-2,-4,-5,-3,0,-1,-3,-5,-5,0,3,1,-4,0,0,0,0,-4,1,0
        }
    };

    private string expectedAnswer = "";
    private string enteredAnswer = "";
    private string screenText = "";
    private int preffered = -1;
    private string buttonFunctions = "01234.56789";
    
void Awake()
    {
        ModuleId = ModuleIdCounter++;
        for (int i = 0; i < 5; i++)
        {
            Buttons[i].GetComponent<MeshRenderer>().material.color = new Color(0,1, 0);
            Buttons[10-i].GetComponent<MeshRenderer>().material.color = new Color(1, 0, 0);
        }
        Buttons[5].GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1);
        for (int i = 0; i < 11; i++)
        {
            int i1 = i;
            Buttons[i1].GetComponent<KMSelectable>().OnInteract += delegate
            {
                press(i1);
                return false;
            };
        }
    }

    void send()
    {
        if (enteredAnswer == expectedAnswer)
        {
            if (stage == 1)
            {
                GetComponent<KMBombModule>().HandlePass();
                pair[0].GetComponent<MeshRenderer>().material.mainTexture = null;
                pair[1].GetComponent<MeshRenderer>().material.mainTexture = null;
                pair[0].GetComponent<MeshRenderer>().material.color = Color.black;
                pair[1].GetComponent<MeshRenderer>().material.color = Color.black;
                currentNames.text = "Solved!";
                for (int i=0; i<5; i++)people[i].GetComponent<MeshRenderer>().material.color = Color.white;
                ModuleSolved = true;
            }
            else generateOneStage();
        }
        else
        {
            GetComponent<KMBombModule>().HandleStrike();
        }
    }

    void press(int button)
    {
        Audio.HandlePlaySoundAtTransform(pressSound.name, transform);
        if (ModuleSolved) return;
        if ((enteredAnswer.Contains('.')||enteredAnswer == "") && button == 5) return;
        if (enteredAnswer == "")
        {
            enteredAnswer += button < 5 ? "+" : "-";
        } 
        else if (enteredAnswer.Length == 6)
        {
            if (button < 5) send();
            enteredAnswer = "";
        }
        else
        {
            enteredAnswer+=buttonFunctions[button].ToString();
        }
        if (!ModuleSolved) currentNames.text = enteredAnswer == "" ? screenText : enteredAnswer;
        
    }

    sbyte pairOfPerson(int a, int b, int person)
    {
        if (a > b) a = a ^ b ^ (b = a);
        int index = 37 * 38 / 2 - (37 - a) * (38 - a) / 2 + b - a - 1;
        return data[person][index];
    }

    decimal getAnswer(List <int> toons, List <int> apperance, List <int> creators)
    {
        decimal unweightedTopScore = 
        (
            pairOfPerson(toons[1-1], toons[2-1], creators[0])+
            pairOfPerson(toons[1-1], toons[3-1], creators[0])+
            pairOfPerson(toons[1-1], toons[4-1], creators[0])+
            pairOfPerson(toons[1-1], toons[5-1], creators[0])+
            pairOfPerson(toons[2-1], toons[3-1], creators[0])+
            pairOfPerson(toons[2-1], toons[4-1], creators[0])+
            pairOfPerson(toons[2-1], toons[5-1], creators[0])+
            pairOfPerson(toons[3-1], toons[4-1], creators[0])+
            pairOfPerson(toons[3-1], toons[5-1], creators[0])+
            pairOfPerson(toons[4-1], toons[5-1], creators[0])
            ) / 10m;
        decimal unweightedBottomScore = 
        (
            pairOfPerson(toons[1-1], toons[2-1], creators[1])+
            pairOfPerson(toons[1-1], toons[3-1], creators[1])+
            pairOfPerson(toons[1-1], toons[4-1], creators[1])+
            pairOfPerson(toons[1-1], toons[5-1], creators[1])+
            pairOfPerson(toons[2-1], toons[3-1], creators[1])+
            pairOfPerson(toons[2-1], toons[4-1], creators[1])+
            pairOfPerson(toons[2-1], toons[5-1], creators[1])+
            pairOfPerson(toons[3-1], toons[4-1], creators[1])+
            pairOfPerson(toons[3-1], toons[5-1], creators[1])+
            pairOfPerson(toons[4-1], toons[5-1], creators[1])
            ) / 10m;
        int[] powers = new int [5]{1,3,9,27,81};
        decimal TopWeight = ((apperance.Select((x,i) => (x-1)*(powers[4-i])).Sum()) / 242m) + 0.5m;
        decimal BottomWeight = 1 - TopWeight;
        decimal answer = (unweightedTopScore * TopWeight) + (unweightedBottomScore * BottomWeight);
        return answer;
    }

    string floatToString(decimal value)
    {
        int num0 = (int)(value * 1000);
        int num = Math.Abs(num0);
        string ans = num / 1000 + (num % 1000 < 10 ? ".00" : num % 1000 < 100 ? ".0" : ".") + num % 1000;
        return (num0<0?"-":"+") + ans;
    }
    
    void generateOneStage()
    {
        string[] apperanceNames = new string[] {"Twisted", "Regular", "Doodle"};
        string[] toonsNames = new string[] {"Astro","Bassie","Bobette","Blot","Brusha","Boxten","Brightney","Cocoa","Connie","Cosmo","Dandy","Dyle","Eclipse","Eggson","Finn","Flutter","Flyte","Gigi","Ginger","Glisten","Goob","Looey","Poppy","R&D","Ribecca","Rodger","Rudie","Scraps","Shrimpo","Shelly","Soulvester","Sprout","Squirm","Teagan","Tisha","Vee","Waxwell","Yatta"};
        stage++;
        stageCounter.text = stage + " / 1";
        List <int> toons = Enumerable.Range(0,36).ToList().Shuffle().Take(5).ToList();
        List <int> apperance = Enumerable.Range(0,5).Select(x => UnityEngine.Random.Range(0,3)).ToList();
        List <int> creators = Enumerable.Range(0,6).ToList().Shuffle().Take(2).ToList();
        Debug.LogFormat("[Not Ship Review #{0}] The toons present are: {1},{2},{3},{4},{5}.", ModuleId, toonsNames[toons[0]],toonsNames[toons[1]],toonsNames[toons[2]],toonsNames[toons[3]],toonsNames[toons[4]]);
        Debug.LogFormat("[Not Ship Review #{0}] The creators present are: {1} and {2}.", ModuleId, names[creators[0]],names[creators[1]]);
        Debug.LogFormat("[Not Ship Review #{0}] The apperance of all toons present are: {1},{2},{3},{4},{5}.", ModuleId, apperanceNames[apperance[0]],apperanceNames[apperance[1]],apperanceNames[apperance[2]],apperanceNames[apperance[3]],apperanceNames[apperance[4]]);
        
        decimal answer = getAnswer(toons,apperance,creators);
        for (int i = 0; i < 5; i++){
            people[i].GetComponent<MeshRenderer>().material.mainTexture = 
                apperance[i] == 0? twistedTexture[toons[i]]:
                apperance[i] == 1? toonsTexture[toons[i]]:
                doodlesTexture[toons[i]];
        }
        pair[0].GetComponent<MeshRenderer>().material.mainTexture = 
            creatorsTexture[creators[0]];
        pair[1].GetComponent<MeshRenderer>().material.mainTexture = 
            creatorsTexture[creators[1]];
       screenText = names[creators[0]] + "\n" + names[creators[1]];
       currentNames.text = screenText;
       Debug.LogFormat("[Not Ship Review #{0}] The answer is: {1}", ModuleId, floatToString(answer));
       expectedAnswer = floatToString(answer);
       
    }
    
    void Start()
    {
        generateOneStage();
    }

#pragma warning disable 414
    private readonly string TwitchHelpMessage = @"Use !{0} <rate> to input the rate. For example: !{0} +2.450";
#pragma warning restore 414

    IEnumerator ProcessTwitchCommand(string Command)
    {
        yield return null;
        if (!Command.RegexMatch(@"[+-]\d\.\d\d\d")) yield return "sendtochaterror Invalid command!";
        else
        {
            for (int i = 0; i < Command.Length; i++)
            {
                switch (Command[i])
                {
                    case '+': case '0': press(0); break;
                    case '1': press(1); break;
                    case '2': press(2); break;
                    case '3': press(3); break;
                    case '4': press(4); break;
                    case '-': case '5': press(6); break;
                    case '6': press(7); break;
                    case '7': press(8); break;
                    case '8': press(9); break;
                    case '9': press(10); break;
                    case '.': press(5); break;
                    default: yield return "sendtochaterror Invalid command!"; break;
                }

                yield return new WaitForSeconds(0.15f);
            }
            press(0);
        }

        
    }

    IEnumerator TwitchHandleForcedSolve()
    {
        yield return null;
        while (!ModuleSolved)
        {
            while (enteredAnswer != "")
            {
                press(6);
                yield return new WaitForSeconds(0.15f);
            } 
            yield return ProcessTwitchCommand(expectedAnswer);
        }
    }

}
