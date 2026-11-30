using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using System.Collections.Generic;

// Monta a fase e o menu inicial usando os scripts do jogo.
// Pode rodar de novo: os objetos criados antes sao apagados e recriados.
public static class MontarFase
{
    const string CenaFase = "Assets/Scenes/MainScene.unity";
    const string CenaMenu = "Assets/Scenes/MenuInicial.unity";
    const string PastaPrefabs = "Assets/Prefabs";

    [MenuItem("Zombie Rural/1 - Montar MainScene")]
    public static void MontarMainScene()
    {
        if (!AssetDatabase.IsValidFolder(PastaPrefabs))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        GameObject bala = CriarPrefabBala();
        GameObject prefabMunicao = CriarPrefabItem("Item_Municao", TipoItem.Municao, Color.yellow, 15);
        GameObject prefabKit = CriarPrefabItem("Item_Kit", TipoItem.KitMedico, Color.red, 30);

        Scene cena = EditorSceneManager.OpenScene(CenaFase);

        // apaga o que o script criou na rodada anterior
        string[] criados = { "GameManager", "HUD", "Horda", "ZonaHorda", "Helicoptero", "Itens" };
        foreach (string nome in criados)
        {
            GameObject antigo = GameObject.Find(nome);
            if (antigo != null)
            {
                Object.DestroyImmediate(antigo);
            }
        }

        GameObject player = GameObject.Find("Player");
        GameObject zombies = GameObject.Find("Zombies");
        if (player == null || zombies == null)
        {
            Debug.LogError("Nao achei o Player ou o grupo Zombies na cena.");
            return;
        }

        // o Animator antigo nao e mais usado: os sprites sao trocados pelo AnimacaoSprite
        foreach (Animator a in player.GetComponents<Animator>())
        {
            Object.DestroyImmediate(a);
        }
        foreach (Animator a in zombies.GetComponentsInChildren<Animator>(true))
        {
            Object.DestroyImmediate(a);
        }

        // ---------- jogador ----------
        PlayerController pc = player.GetComponent<PlayerController>();
        pc.balaPrefab = bala;
        pc.spriteOlhaParaDireita = false; // a linha de cima dos sheets esta virada para a esquerda
        pc.animCapitao = CriarAnimacao(player, "Sobrevivente1", "Run.png"); // Capitao
        pc.animCapita = CriarAnimacao(player, "Sobrevivente2", "Run.png");  // Capita

        // ---------- zumbis ----------
        List<Transform> zumbis = zombies.transform.Cast<Transform>()
            .Where(t => t.name.StartsWith("Zombie"))
            .ToList();
        foreach (Transform t in zumbis)
        {
            ConfigurarZumbi(t.gameObject);
        }

        // ---------- horda final (ultimos 12 zumbis, ficam escondidos ate o jogador chegar) ----------
        Bounds mapa = LimitesDoMapa();
        Vector3 abrigo = new Vector3(mapa.max.x - 4f, mapa.center.y, 0f);

        GameObject horda = new GameObject("Horda");
        horda.transform.position = abrigo;

        System.Random sorteio = new System.Random(7);
        foreach (Transform t in zumbis.Skip(zumbis.Count - 12))
        {
            t.SetParent(horda.transform, true);
            t.position = abrigo + new Vector3(sorteio.Next(-300, 300) / 100f, sorteio.Next(-200, 200) / 100f, 0f);
        }

        // ---------- zona que ativa a horda (antes do abrigo) ----------
        GameObject zona = new GameObject("ZonaHorda");
        zona.transform.position = new Vector3(abrigo.x - 6f, abrigo.y, 0f);
        BoxCollider2D caixaZona = zona.AddComponent<BoxCollider2D>();
        caixaZona.isTrigger = true;
        caixaZona.size = new Vector2(3f, 6f);
        zona.AddComponent<ZonaHorda>();

        // ---------- helicoptero ----------
        GameObject heli = new GameObject("Helicoptero");
        heli.transform.position = abrigo + new Vector3(4.5f, 0f, 0f);
        heli.transform.localScale = Vector3.one * 0.4f;
        SpriteRenderer srHeli = heli.AddComponent<SpriteRenderer>();
        srHeli.sprite = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/Helli.png").OfType<Sprite>().FirstOrDefault();
        srHeli.sortingOrder = 4;
        BoxCollider2D caixaHeli = heli.AddComponent<BoxCollider2D>();
        caixaHeli.isTrigger = true;
        caixaHeli.size = new Vector2(5f, 3f);
        Helicoptero helicoptero = heli.AddComponent<Helicoptero>();

        // ---------- itens espalhados pelo caminho ----------
        GameObject itens = new GameObject("Itens");
        float xInicio = player.transform.position.x + 8f;
        float xFim = abrigo.x - 8f;
        for (int i = 0; i < 9; i++)
        {
            GameObject prefab = (i % 3 == 2) ? prefabKit : prefabMunicao;
            float x = Mathf.Lerp(xInicio, xFim, (i + 0.5f) / 9f);
            float y = player.transform.position.y + sorteio.Next(-300, 300) / 100f;
            GameObject item = (GameObject)PrefabUtility.InstantiatePrefab(prefab, itens.transform);
            item.transform.position = new Vector3(x, y, 0f);
        }

        // ---------- HUD ----------
        GameObject hud = CriarCanvas("HUD");
        Transform raiz = hud.transform;

        TextMeshProUGUI txtVida = CriarTexto(raiz, "TextoVida", "Vida: 100/100", 36, TextAlignmentOptions.Left, new Vector2(0, 1), new Vector2(40, -40), new Vector2(600, 60));
        TextMeshProUGUI txtMunicao = CriarTexto(raiz, "TextoMunicao", "Municao: 30/60", 36, TextAlignmentOptions.Left, new Vector2(0, 1), new Vector2(40, -90), new Vector2(600, 60));
        TextMeshProUGUI txtObjetivo = CriarTexto(raiz, "TextoObjetivo", "", 28, TextAlignmentOptions.Left, new Vector2(0, 1), new Vector2(40, -140), new Vector2(900, 60));
        TextMeshProUGUI txtPontos = CriarTexto(raiz, "TextoPontos", "Pontos: 0", 36, TextAlignmentOptions.Right, new Vector2(1, 1), new Vector2(-40, -40), new Vector2(600, 60));
        TextMeshProUGUI txtTempo = CriarTexto(raiz, "TextoTempo", "Tempo: 05:00", 36, TextAlignmentOptions.Center, new Vector2(0.5f, 1), new Vector2(0, -40), new Vector2(400, 60));
        TextMeshProUGUI txtMensagem = CriarTexto(raiz, "TextoMensagem", "", 44, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0, 250), new Vector2(1400, 100));

        // painel da tela final (comeca escondido)
        GameObject painel = new GameObject("PainelFinal", typeof(RectTransform), typeof(Image));
        painel.transform.SetParent(raiz, false);
        RectTransform rtPainel = painel.GetComponent<RectTransform>();
        rtPainel.anchorMin = Vector2.zero;
        rtPainel.anchorMax = Vector2.one;
        rtPainel.offsetMin = Vector2.zero;
        rtPainel.offsetMax = Vector2.zero;
        Image fundo = painel.GetComponent<Image>();
        fundo.sprite = Caixa();
        fundo.type = Image.Type.Sliced;
        fundo.color = new Color(0f, 0f, 0f, 0.85f);

        TextMeshProUGUI txtResultado = CriarTexto(painel.transform, "TextoResultado", "", 110, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0, 200), new Vector2(1400, 160));
        TextMeshProUGUI txtMotivo = CriarTexto(painel.transform, "TextoMotivo", "", 40, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0, 90), new Vector2(1400, 60));
        TextMeshProUGUI txtPontuacao = CriarTexto(painel.transform, "TextoPontuacao", "", 56, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(1000, 80));
        Button btnJogarNovamente = CriarBotao(painel.transform, "Jogar novamente", new Vector2(0.5f, 0.5f), new Vector2(-230, -160), new Vector2(380, 90));
        Button btnMenu = CriarBotao(painel.transform, "Menu inicial", new Vector2(0.5f, 0.5f), new Vector2(230, -160), new Vector2(380, 90));

        CriarEventSystem();

        // ---------- GameManager ----------
        GameObject gmGO = new GameObject("GameManager");
        GameManager gm = gmGO.AddComponent<GameManager>();
        gm.jogador = pc;
        gm.hordaFinal = horda;
        gm.helicoptero = helicoptero;
        gm.tempoTotal = 300f;
        gm.textoVida = txtVida;
        gm.textoMunicao = txtMunicao;
        gm.textoPontos = txtPontos;
        gm.textoTempo = txtTempo;
        gm.textoObjetivo = txtObjetivo;
        gm.textoMensagem = txtMensagem;
        gm.painelFinal = painel;
        gm.textoResultado = txtResultado;
        gm.textoMotivo = txtMotivo;
        gm.textoPontuacaoFinal = txtPontuacao;

        UnityEventTools.AddVoidPersistentListener(btnJogarNovamente.onClick, new UnityAction(gm.JogarNovamente));
        UnityEventTools.AddVoidPersistentListener(btnMenu.onClick, new UnityAction(gm.VoltarAoMenu));

        painel.SetActive(false);

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);

        Debug.Log("MainScene montada. Confira a posicao do ZonaHorda, Helicoptero e Itens, porque o script usa os limites do mapa.");
    }

    [MenuItem("Zombie Rural/2 - Criar MenuInicial")]
    public static void CriarMenuInicial()
    {
        Scene cena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.1f, 0.08f);

        GameObject canvas = CriarCanvas("Menu");
        Transform raiz = canvas.transform;

        CriarTexto(raiz, "Titulo", "INVASAO ZUMBI NA CHAPADA DIAMANTINA", 60, TextAlignmentOptions.Left, new Vector2(0, 1), new Vector2(60, -60), new Vector2(1100, 100));
        TextMeshProUGUI instrucoes = CriarTexto(raiz, "Instrucoes", "", 26, TextAlignmentOptions.TopLeft, new Vector2(0, 1), new Vector2(60, -180), new Vector2(1000, 560));
        TextMeshProUGUI personagem = CriarTexto(raiz, "TextoPersonagem", "", 40, TextAlignmentOptions.Left, new Vector2(0, 0), new Vector2(60, 260), new Vector2(900, 60));

        Button btnCapitao = CriarBotao(raiz, "Capitao", new Vector2(0, 0), new Vector2(60, 120), new Vector2(240, 80));
        Button btnCapita = CriarBotao(raiz, "Capita", new Vector2(0, 0), new Vector2(320, 120), new Vector2(240, 80));
        Button btnJogar = CriarBotao(raiz, "Jogar", new Vector2(0, 0), new Vector2(580, 120), new Vector2(240, 80));
        Button btnSair = CriarBotao(raiz, "Sair", new Vector2(0, 0), new Vector2(840, 120), new Vector2(240, 80));

        // os dois personagens aparecem do lado direito da tela
        CriarPreview("Preview_Capitao", "Sobrevivente1", new Vector3(4.5f, -0.5f, 0f));
        CriarPreview("Preview_Capita", "Sobrevivente2", new Vector3(7.5f, -0.5f, 0f));

        CriarEventSystem();

        GameObject menuGO = new GameObject("MenuInicial");
        MenuInicial menu = menuGO.AddComponent<MenuInicial>();
        menu.textoPersonagem = personagem;
        menu.textoInstrucoes = instrucoes;
        menu.nomeDaFase = "MainScene";

        UnityEventTools.AddVoidPersistentListener(btnCapitao.onClick, new UnityAction(menu.EscolherCapitao));
        UnityEventTools.AddVoidPersistentListener(btnCapita.onClick, new UnityAction(menu.EscolherCapita));
        UnityEventTools.AddVoidPersistentListener(btnJogar.onClick, new UnityAction(menu.Jogar));
        UnityEventTools.AddVoidPersistentListener(btnSair.onClick, new UnityAction(menu.Sair));

        EditorSceneManager.SaveScene(cena, CenaMenu);

        // ordem de cenas no build: menu primeiro, depois a fase
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(CenaMenu, true),
            new EditorBuildSettingsScene(CenaFase, true)
        };

        Debug.Log("MenuInicial criado e adicionado ao Build Settings junto com a MainScene.");
    }

    // ---------- personagens e zumbis ----------

    static AnimacaoSprite CriarAnimacao(GameObject go, string pasta, string arquivoAndar)
    {
        foreach (AnimacaoSprite velha in go.GetComponents<AnimacaoSprite>())
        {
            Object.DestroyImmediate(velha);
        }

        string caminho = "Assets/Sprites/" + pasta + "/";
        AnimacaoSprite anim = go.AddComponent<AnimacaoSprite>();
        anim.parado = LinhaDoSheet(caminho + "Idle.png", 0);
        anim.andando = LinhaDoSheet(caminho + arquivoAndar, 0);
        anim.atacando = LinhaDoSheet(caminho + "Attack1.png", 0);
        anim.morrendo = LinhaDoSheet(caminho + "Die.png", 0);
        anim.quadrosPorSegundo = 12f;

        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr != null && anim.parado.Length > 0)
        {
            sr.sprite = anim.parado[0];
        }
        return anim;
    }

    static void ConfigurarZumbi(GameObject go)
    {
        foreach (Zumbi velho in go.GetComponents<Zumbi>())
        {
            Object.DestroyImmediate(velho);
        }

        string pasta;
        string andar;
        TipoZumbi tipo;

        // Zombie1 = Andarilho, Zombie2 = Turista, Zombie3 = Trabalhador
        if (go.name.StartsWith("Zombie2"))
        {
            pasta = "Zombie2";
            andar = "Run.png";
            tipo = TipoZumbi.Turista;
        }
        else if (go.name.StartsWith("Zombie3"))
        {
            pasta = "Zombie3";
            andar = "Walk.png";
            tipo = TipoZumbi.Trabalhador;
        }
        else
        {
            pasta = "Zombie1";
            andar = "Walk.png";
            tipo = TipoZumbi.Andarilho;
        }

        Zumbi zumbi = go.AddComponent<Zumbi>();
        zumbi.tipo = tipo;
        CriarAnimacao(go, pasta, andar);
    }

    // Pega uma linha do sprite sheet. Linha 0 = a de cima.
    static Sprite[] LinhaDoSheet(string caminho, int linha)
    {
        Sprite[] todos = AssetDatabase.LoadAllAssetsAtPath(caminho).OfType<Sprite>().ToArray();
        if (todos.Length == 0)
        {
            Debug.LogError("Nao achei sprites em " + caminho);
            return new Sprite[0];
        }

        List<IGrouping<float, Sprite>> linhas = todos
            .GroupBy(s => s.rect.y)
            .OrderByDescending(g => g.Key)
            .ToList();

        return linhas[linha].OrderBy(s => s.rect.x).ToArray();
    }

    static Bounds LimitesDoMapa()
    {
        TilemapRenderer[] tiles = Object.FindObjectsByType<TilemapRenderer>(FindObjectsSortMode.None);
        if (tiles.Length == 0)
        {
            return new Bounds(Vector3.zero, Vector3.one * 40f);
        }

        Bounds total = tiles[0].bounds;
        foreach (TilemapRenderer t in tiles)
        {
            total.Encapsulate(t.bounds);
        }
        return total;
    }

    // ---------- prefabs ----------

    static GameObject CriarPrefabBala()
    {
        GameObject go = new GameObject("Bala");
        go.transform.localScale = Vector3.one * 0.25f;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Caixa();
        sr.color = Color.yellow;
        sr.sortingOrder = 6;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        go.AddComponent<Rigidbody2D>();
        go.AddComponent<Bala>();

        return SalvarPrefab(go, PastaPrefabs + "/Bala.prefab");
    }

    static GameObject CriarPrefabItem(string nome, TipoItem tipo, Color cor, int quantidade)
    {
        GameObject go = new GameObject(nome);
        go.transform.localScale = Vector3.one * 0.5f;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Caixa();
        sr.color = cor;
        sr.sortingOrder = 3;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;

        Item item = go.AddComponent<Item>();
        item.tipo = tipo;
        item.quantidade = quantidade;
        item.pontos = 5;

        return SalvarPrefab(go, PastaPrefabs + "/" + nome + ".prefab");
    }

    static GameObject SalvarPrefab(GameObject go, string caminho)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, caminho);
        Object.DestroyImmediate(go);
        return prefab;
    }

    // ---------- UI ----------

    static Sprite Caixa()
    {
        return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
    }

    static GameObject CriarCanvas(string nome)
    {
        GameObject go = new GameObject(nome, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler escala = go.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        return go;
    }

    static void CriarEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
    }

    static TextMeshProUGUI CriarTexto(Transform pai, string nome, string texto, float tamanho, TextAlignmentOptions alinhamento, Vector2 ancora, Vector2 posicao, Vector2 tamanhoCaixa)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        go.transform.SetParent(pai, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = ancora;
        rt.anchorMax = ancora;
        rt.pivot = ancora;
        rt.anchoredPosition = posicao;
        rt.sizeDelta = tamanhoCaixa;

        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = texto;
        t.fontSize = tamanho;
        t.alignment = alinhamento;
        t.color = Color.white;
        return t;
    }

    static Button CriarBotao(Transform pai, string texto, Vector2 ancora, Vector2 posicao, Vector2 tamanho)
    {
        GameObject go = new GameObject("Botao_" + texto, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(pai, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = ancora;
        rt.anchorMax = ancora;
        rt.pivot = ancora;
        rt.anchoredPosition = posicao;
        rt.sizeDelta = tamanho;

        Image img = go.GetComponent<Image>();
        img.sprite = Caixa();
        img.type = Image.Type.Sliced;
        img.color = new Color(0.25f, 0.2f, 0.15f);

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;

        CriarTexto(go.transform, "Texto", texto, 34, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), Vector2.zero, tamanho);
        return btn;
    }

    static void CriarPreview(string nome, string pasta, Vector3 posicao)
    {
        GameObject go = new GameObject(nome);
        go.transform.position = posicao;
        go.transform.localScale = Vector3.one * 2.5f;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        Sprite[] idle = LinhaDoSheet("Assets/Sprites/" + pasta + "/Idle.png", 0);
        if (idle.Length > 0)
        {
            sr.sprite = idle[0];
        }
    }
}
