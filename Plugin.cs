using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Hazel;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FalasMod
{
    [BepInPlugin("jonas.falas", "Falas do Jonas", "1.0.0")]
    [BepInProcess("Among Us.exe")]
    public class Plugin : BasePlugin
    {
        public override void Load() => new Harmony("jonas.falas").PatchAll();
    }

    public class Fala
    {
        public string Texto, Simbolo; public Color Cor; public char Olho, Boca;
        public Fala(string t, string cor, char olho, char boca, string simbolo)
        { Texto = t; Olho = olho; Boca = boca; Simbolo = simbolo; ColorUtility.TryParseHtmlString(cor, out Cor); }
    }

    public static class Falas
    {
        public const byte Rpc = 213;
        // Olhos: n=normal f=fechado c=coração x=arregalado s=semicerrado
        // Boca:  s=sorriso o=aberta t=triste r=reta d=gargalhada
        // Símbolo: 5x5, linhas separadas por /
        public static readonly Fala[] Lista =
        {
            new Fala("Oi", "#4FC3F7",'n','s', "#...#/#...#/#####/#...#/#...#"),
            new Fala("Tu tá SUS", "#FF5252",'s','r', "..#../..#../..#../...../..#.."),
            new Fala("Tu tá safe", "#66BB6A",'n','s', "...../....#/...#./#.#../.#..."),
            new Fala("Eu tenho scan", "#26C6DA",'n','s', "#####/...../#####/...../#####"),
            new Fala("Socorro", "#FF7043",'x','o', "#####/#...#/#.#.#/#...#/#####"),
            new Fala("Vamos arrumar a sabotagem", "#FFCA28",'s','r', "##.../###../.###./..###/...##"),
            new Fala("Ei você aí", "#AB47BC",'n','o', "..#../...#./#####/...#./..#.."),
            new Fala("Vamos dançar", "#EC407A",'f','d', "..###/..#.#/..#../###../###.."),
            new Fala("Tu é gay?", "#BA68C8",'n','r', ".###./#...#/..##./...../..#.."),
            new Fala("Eu não", "#90A4AE",'s','r', "#...#/.#.#./..#../.#.#./#...#"),
            new Fala("Eu sou impostor", "#C62828",'s','s', "..#../..#../.###./..#../..#.."),
            new Fala("Eu sou inocente", "#FFF176",'n','s', ".###./#...#/.###./...../....."),
            new Fala("Nossa te amo", "#F48FB1",'c','s', ".#.#./#####/#####/.###./..#.."),
            new Fala("Ah eu vou chorar", "#42A5F5",'f','t', "..#../..#../.###./#####/.###."),
            new Fala("Aí que susto", "#FFA726",'x','o', "#.#.#/.###./##.##/.###./#.#.#"),
            new Fala("Aí eu vou dormir", "#7E57C2",'f','r', "#####/...#./..#../.#.../#####"),
            new Fala("Aí você é hilário", "#D4E157",'f','d', "#...#/#...#/#####/...../#####"),
            new Fala("Tô na paz e vc?", "#81C784",'f','s', "#...#/#...#/.#.#./..#../.###."),
            new Fala("Salve", "#4DB6AC",'n','d', "#.#.#/#.#.#/#####/#####/.###."),
            new Fala("67", "#FF8A65",'x','d', "##.../#..../##.../##.../....."),
            new Fala("Terminei minhas tasks", "#9CCC65",'f','s', "#####/#..##/##.##/#...#/#####"),
        };

        static readonly Sprite[] cache = new Sprite[32];
        static Sprite branco;

        static Sprite Criar(int s, Func<int, int, Color> pixel, float ppu)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            for (int y = 0; y < s; y++) for (int x = 0; x < s; x++) t.SetPixel(x, y, pixel(x, y));
            t.Apply();
            t.hideFlags = HideFlags.HideAndDontSave;
            var sp = Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), ppu);
            sp.hideFlags = HideFlags.HideAndDontSave;
            return sp;
        }

        public static Sprite Branco => branco != null ? branco : (branco = Criar(4, (x, y) => Color.white, 4));

        static bool D(float x, float y, float cx, float cy, float r) => (x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r;

        public static Sprite Icone(int i)
        {
            if (cache[i] != null) return cache[i];
            var f = Lista[i];
            var linhas = f.Simbolo.Split('/');
            var tinta = new Color(0.1f, 0.08f, 0.14f);
            return cache[i] = Criar(96, (x, y) =>
            {
                // selo com o símbolo
                if (D(x, y, 72, 72, 22))
                {
                    int col = (x - 60) / 5, lin = (84 - y) / 5;
                    if (x >= 60 && x < 85 && y > 59 && y <= 84 && linhas[lin][col] == '#') return tinta;
                    return D(x, y, 72, 72, 19) ? Color.white : tinta;
                }
                if (!D(x, y, 44, 42, 40)) return Color.clear;
                if (!D(x, y, 44, 42, 36)) return tinta;
                foreach (int ex in new[] { 30, 56 })
                {
                    if (f.Olho == 'n' && D(x, y, ex, 50, 6)) return D(x, y, ex + 2, 52, 2) ? Color.white : tinta;
                    if (f.Olho == 'x' && D(x, y, ex, 50, 9)) return D(x, y, ex, 50, 4) || !D(x, y, ex, 50, 7) ? tinta : Color.white;
                    if (f.Olho == 'f' && D(x, y, ex, 47, 8) && !D(x, y, ex, 47, 4) && y >= 49) return tinta;
                    if (f.Olho == 's' && Math.Abs(x - ex) <= 8 && y >= 47 && y <= 51) return tinta;
                    if (f.Olho == 'c' && (D(x, y, ex - 4, 53, 5) || D(x, y, ex + 4, 53, 5) || (y <= 52 && y >= 42 && Math.Abs(x - ex) <= y - 42))) return new Color(0.85f, 0.05f, 0.2f);
                }
                if (f.Boca == 's' && D(x, y, 43, 32, 15) && !D(x, y, 43, 32, 10) && y < 28) return tinta;
                if (f.Boca == 't' && D(x, y, 43, 18, 14) && !D(x, y, 43, 18, 9) && y > 23) return tinta;
                if (f.Boca == 'o' && D(x, y, 43, 24, 9)) return tinta;
                if (f.Boca == 'r' && Math.Abs(x - 43) <= 12 && y >= 23 && y <= 27) return tinta;
                if (f.Boca == 'd' && D(x, y, 43, 31, 17) && y <= 31) return y > 27 ? Color.white : tinta;
                if (D(x, y, 26, 66, 7)) return Color.Lerp(f.Cor, Color.white, 0.6f); // brilho
                return Color.Lerp(f.Cor * 0.75f, f.Cor, y / 70f) + new Color(0, 0, 0, 1);
            }, 128);
        }

        // cada fala tem seu próprio movimento
        public static void Animar(int i, float t, Transform tr)
        {
            float s = Mathf.Sin(t * 10), a = Mathf.Abs(s), x = 0, y = 0, rot = 0, sx = 1, sy = 1;
            switch (i)
            {
                case 0: rot = s * 25; break;                                   // acena
                case 1: sx = sy = 1 + a * 0.35f; break;                        // pulsa
                case 2: y = a * 0.15f; break;                                  // pulinho
                case 3: sy = Mathf.Cos(t * 5); break;                          // escaneia
                case 4: x = Mathf.Sin(t * 45) * 0.12f; break;                  // treme
                case 5: rot = Mathf.PingPong(t * 180, 70) - 35; break;         // martela
                case 6: x = a * 0.25f; break;                                  // cutuca
                case 7: x = s * 0.25f; rot = -s * 20; y = a * 0.1f; break;     // dança
                case 8: sx = Mathf.Cos(t * 6); break;                          // vira
                case 9: x = Mathf.Sin(t * 14) * 0.2f; break;                   // nega
                case 10: rot = -t * 360; break;                                // gira
                case 11: y = Mathf.Sin(t * 3) * 0.15f; break;                  // flutua
                case 12: sx = sy = 1 + Mathf.Pow(a, 6) * 0.45f; break;         // coração
                case 13: y = -Mathf.Repeat(t, 0.7f) * 0.3f; x = s * 0.04f; break; // chora
                case 14: sx = sy = t < 0.3f ? t * 6 : 1; y = t < 0.6f ? Mathf.Sin(t * 5.2f) * 0.5f : 0; break;
                case 15: rot = Mathf.Sin(t * 2) * 20; sx = sy = 1 + Mathf.Sin(t * 3) * 0.1f; break; // ronca
                case 16: sx = 1 + s * 0.2f; sy = 1 - s * 0.2f; break;          // gargalha
                case 17: rot = Mathf.Sin(t * 3) * 12; x = Mathf.Sin(t * 3) * 0.1f; break; // zen
                case 18: rot = s * 15; y = a * 0.25f; break;                   // salve
                case 19: y = s * 0.2f; rot = s * 30; break;                    // 67
                case 20: sx = sy = Mathf.Min(1.2f, t * 3); rot = t < 0.6f ? t * 600 : 0; break; // vitória
            }
            tr.localPosition = new Vector3(x, y, 0);
            tr.localEulerAngles = new Vector3(0, 0, rot);
            tr.localScale = new Vector3(sx, sy, 1);
        }
    }

    public static class Tela
    {
        class Balao { public byte Dono; public int Fala; public float Inicio; public GameObject Raiz; public Transform Icone; }
        static readonly List<Balao> baloes = new();
        static GameObject botao, painel;
        static float proximoUso;

        static GameObject Obj(string nome, Transform pai, Vector3 pos, Sprite sp, int ordem, int layer)
        {
            var o = new GameObject(nome) { layer = layer };
            o.transform.SetParent(pai, false);
            o.transform.localPosition = pos;
            if (sp != null) { var r = o.AddComponent<SpriteRenderer>(); r.sprite = sp; r.sortingOrder = ordem; }
            return o;
        }

        static void Texto(Transform pai, string txt, Vector3 pos, float tam, float largura, int layer)
        {
            var t = Object.Instantiate(PlayerControl.LocalPlayer.cosmetics.nameText, pai);
            t.gameObject.SetActive(true);
            t.gameObject.layer = layer;
            t.transform.localPosition = pos;
            t.transform.localScale = Vector3.one;
            t.text = txt; t.color = Color.white; t.fontSize = tam;
            t.alignment = TMPro.TextAlignmentOptions.Center;
            t.enableWordWrapping = true;
            t.rectTransform.sizeDelta = new Vector2(largura, 0.6f);
            t.GetComponent<MeshRenderer>().sortingOrder = 210;
        }

        static void CriarHud(HudManager hud)
        {
            botao = Obj("BotaoFalas", hud.transform, Vector3.zero, Falas.Icone(0), 200, 5);
            Texto(botao.transform, "FALAS", new Vector3(0, -0.45f, -1), 2f, 1.5f, 5);

            painel = Obj("PainelFalas", hud.transform, new Vector3(0, 0, -100), null, 0, 5);
            var fundo = Obj("Fundo", painel.transform, new Vector3(0, 0, 1), Falas.Branco, 201, 5);
            fundo.transform.localScale = new Vector3(9.6f, 4f, 1);
            fundo.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0.85f);
            for (int i = 0; i < Falas.Lista.Length; i++)
            {
                var p = Pos(i);
                var ic = Obj("Item" + i, painel.transform, p + new Vector3(0, 0.2f, 0), Falas.Icone(i), 202, 5);
                ic.transform.localScale = Vector3.one * 0.85f;
                Texto(painel.transform, Falas.Lista[i].Texto, p + new Vector3(0, -0.35f, -1), 1.3f, 1.3f, 5);
            }
            painel.SetActive(false);
        }

        static Vector3 Pos(int i) => new Vector3((i % 7 - 3) * 1.33f, (1 - i / 7) * 1.28f, 0);

        public static void Atualizar(HudManager hud)
        {
            var eu = PlayerControl.LocalPlayer;
            bool emJogo = eu != null && eu.Data != null && eu.cosmetics != null && Camera.main != null;
            bool reuniao = MeetingHud.Instance != null || ExileController.Instance != null;

            for (int i = baloes.Count - 1; i >= 0; i--)
            {
                var b = baloes[i];
                float t = Time.time - b.Inicio;
                if (b.Raiz == null || t > 3.5f || reuniao)
                {
                    if (b.Raiz != null) Object.Destroy(b.Raiz);
                    baloes.RemoveAt(i);
                }
                else Falas.Animar(b.Fala, t, b.Icone);
            }

            if (!emJogo) return;
            if (botao == null) CriarHud(hud);
            botao.SetActive(!reuniao);
            if (reuniao) { painel.SetActive(false); return; }

            float meiaLargura = Camera.main.orthographicSize * Camera.main.aspect;
            botao.transform.localPosition = new Vector3(-meiaLargura + 0.65f, 0.4f, -90);
            if (Input.GetKeyDown(KeyCode.G)) painel.SetActive(!painel.activeSelf);
            if (Input.GetKeyDown(KeyCode.Escape)) painel.SetActive(false);
            if (!Input.GetMouseButtonDown(0)) return;

            Vector3 m = hud.transform.InverseTransformPoint(Camera.main.ScreenToWorldPoint(Input.mousePosition));
            if (painel.activeSelf)
            {
                for (int i = 0; i < Falas.Lista.Length; i++)
                    if (Mathf.Abs(m.x - Pos(i).x) < 0.65f && Mathf.Abs(m.y - Pos(i).y) < 0.62f) { Enviar(i); break; }
                painel.SetActive(false);
            }
            else if (Vector2.Distance(m, botao.transform.localPosition) < 0.55f) painel.SetActive(true);
        }

        static void Enviar(int i)
        {
            if (Time.time < proximoUso) return;
            proximoUso = Time.time + 3f; // anti-spam
            var eu = PlayerControl.LocalPlayer;
            var w = AmongUsClient.Instance.StartRpcImmediately(eu.NetId, Falas.Rpc, SendOption.Reliable, -1);
            w.Write((byte)i);
            AmongUsClient.Instance.FinishRpcImmediately(w);
            Mostrar(eu, i);
        }

        public static void Mostrar(PlayerControl p, int i)
        {
            if (i < 0 || i >= Falas.Lista.Length || p == null || p.Data == null) return;
            if (MeetingHud.Instance != null || p.inVent) return;                    // não revela quem está no duto
            if (p.Data.IsDead && !PlayerControl.LocalPlayer.Data.IsDead) return;    // fantasma só fala com fantasma

            foreach (var b in baloes) if (b.Dono == p.PlayerId && b.Raiz != null) b.Inicio = -99;
            int layer = p.gameObject.layer;
            var raiz = Obj("Balao", p.transform, new Vector3(0, 1.35f, -20), null, 0, layer);
            var pivo = Obj("Pivo", raiz.transform, Vector3.zero, null, 0, layer);
            var icone = Obj("Icone", pivo.transform, Vector3.zero, Falas.Icone(i), 200, layer);
            Texto(raiz.transform, Falas.Lista[i].Texto, new Vector3(0, 0.6f, -1), 2f, 3f, layer);
            baloes.Add(new Balao { Dono = p.PlayerId, Fala = i, Inicio = Time.time, Raiz = raiz, Icone = icone.transform });
        }
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    static class HudPatch { static void Postfix(HudManager __instance) => Tela.Atualizar(__instance); }

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.HandleRpc))]
    static class RpcPatch
    {
        static void Postfix(PlayerControl __instance, byte callId, MessageReader reader)
        {
            if (callId == Falas.Rpc) Tela.Mostrar(__instance, reader.ReadByte());
        }
    }
}
