using System;
// using System.Collections.Generic;                           // Zbog steka
class R2_T03_06_DFS_BFS_Z01_Broj_belih_oblasti_v0_DFS_RKZ   // DFS Rekurzija         
{
    static void Main()
    {
        int[,] A = Matrica_Ucitaj();                        // Poziv metode za ucitavanje vrednosti svih elemenata matrice
        int N = A.GetLength(0);                             // 2 <= N <= 20 
        int M = A.GetLength(1);                             // 2 <= M <= 20
        int R = 0;                                          // Brojac obelezenih BELIH oblasti
        for (int x = 0; x < N; x++)                         // Obilazimo sva polja u matrici (trazimo prvo BELO polje)
            for (int y = 0; y < M; y++)                     // koriscenjem ugnjezdjenih petlji
                if (A[x, y] == 0)                           // Samo ako je polje (x, y) == BELO (detektujemo prvo belo polje u novoj oblasti)
                {
                    DFS(x, y, A);                           // Pozivamo rekurzivnu funkciju koja ce detektovati i obeleziti sva polja te oblasti i
                    R++;                                    // Uvecavamo brojac obelezenih BELIH oblasti (kada funkcija DFS obelezi sva bela polja u toj oblasti)
                }                                           
        Console.WriteLine(R);                               // Kada se obidje cela matrica sve BELE oblasti su obelezene, pa mozemo ispisati broj BELIH oblasti
    }
    static void DFS(int x0, int y0, int[,] A)               // Obilazi se BELO, neobelezeno polje sa koordinatama (x0, y0)
    {
        A[x0, y0] = -1;                                     // Obelezavamo polje (x0, y0), koje je bilo BELO, da smo ga posetili
        int[] dx = { 0, 1, 0, -1 };                         // Za obilazak sva 4 suseda (smera): desno, dole, levo, gore (IJZS)
        int[] dy = { 1, 0, -1, 0 };                         // Za obilazak sva 4 suseda (smera): desno, dole, levo, gore (IJZS)
        for (int s = 0; s < 4; s++)                         // Obilazak sva 4 suseda (smera)   : z = 0 desno, z = 1 dole, z = 2 levo, z = 3 gore
        {
            int x = x0 + dx[s];                             // x: pozicija sledeceg suseda
            int y = y0 + dy[s];                             // y: pozicija sledeceg suseda
            if (Unutar_matrice(x, y, A) && A[x, y] == 0)    // Samo ako je susedno polje (x, y) == BELO (neobelezeno i unutar matrice), onda pozivamo DFS (da bi ga obradili)
                DFS(x, y, A);                               // Rekurzivnim pozivom obelezavamo susedno polje (x, y)
        }
    }
    static bool Unutar_matrice(int x, int y, int[,] A)      // Provera da li se polje (x, y) nalazi u rasponu (unutar) date matrice
    {
        int N = A.GetLength(0);
        int M = A.GetLength(1);
        return x >= 0 && x < N && y >= 0 && y < M;          // Provera da li se polje (x, y) nalazi u rasponu date matrice
    }
    static int[,] Matrica_Ucitaj()                          // Ucitavanje vrednosti svih elemenata matrice
    {
        int N = int.Parse(Console.ReadLine());              // 2 <= N <= 20
        int M = int.Parse(Console.ReadLine());              // 2 <= M <= 20
        int[,] A = new int[N, M];                           // 0 <= A[x, y] <= 1, 0 = BELA, 1 = CRNA (-1 OBELEZENO)
        for (int x = 0; x < N; x++)
        {
            string[] sRed = Console.ReadLine().Split();     // Ucitavamo sledeci red matrice kao string
            for (int y = 0; y < M; y++)
                A[x, y] = int.Parse(sRed[y]);               // 0 <= A[x, y] <= 1, 0 = BELA, 1 = CRNA
        }
        return A;                                           // Vracamo ucitane vredosti matrice u glavni (Main) program
    }
}




// ************************************************************************************
// https://petlja.org/biblioteka/r/Zbirka2/broj_belih_oblasti
// https://petlja.org/biblioteka/r/Zbirka2/broj_belih_oblasti1
// enum Stanje { BELA = 0, CRNA = 1, OBELEZENA = -1 }   // Oznake polja u matrici
