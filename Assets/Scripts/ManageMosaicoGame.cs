using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ManageMosaicoGame : MonoBehaviour
{
    float timer;
    bool partesEmbaralhadas = false;
    bool completou = false;

    public Image parte;
    public Image localMarcado;
    public TextMeshProUGUI timerText;

    public AudioClip inicioAudio;

    float lmLargura = 100;
    float lmAltura = 100;

    float numLinhas = 5;
    float numColunas = 5;

    float numCelulas;

    // float numCelulas = numLinhas * numColunas;

    void criarLocaisMarcados()
    {
        // float numCelulas = numLinhas * numColunas;

        float linha, coluna;

        for(int i = 0; i<numCelulas; i++)
        {
            Vector3 posicaoCentro = new Vector3();
            posicaoCentro = GameObject.Find("ladoDireito").transform.position;
            linha = i % (int)(numLinhas);
            coluna = i / (int)(numColunas);

            Vector3 lmPosicao = new Vector3(
                posicaoCentro.x + lmLargura * (linha - (numLinhas - 1) / 2),
                posicaoCentro.y - lmAltura * (coluna - (numColunas - 1) / 2),
                posicaoCentro.z
            );
            Image lm = (Image)(Instantiate(localMarcado, lmPosicao, Quaternion.identity));

            lm.tag = "" + (i + 1);
            lm.name = "LM" + (i+1);
            lm.transform.SetParent(GameObject.Find("Canvas").transform);
        }
    }

    public void criarPartes()
    {
        float linha, coluna;

        Sprite[] todasSprites = Resources.LoadAll<Sprite>("fios");

        for(int i = 0; i<numCelulas; i++)
        {
            Vector3 posicaoCentro = new Vector3();
            posicaoCentro = GameObject.Find("ladoEsquerdo").transform.position;
            linha = i % (int)(numLinhas);
            coluna = i / (int)(numColunas);

            Vector3 lmPosicao = new Vector3(
                posicaoCentro.x + lmLargura * (linha - (numLinhas - 1) / 2),
                posicaoCentro.y - lmAltura * (coluna - (numColunas - 1) / 2),
                posicaoCentro.z
            );
            Image lm = (Image)(Instantiate(parte, lmPosicao, Quaternion.identity));

            lm.tag = "" + (i + 1);
            lm.name = "Parte" + (i + 1);
            lm.transform.SetParent(GameObject.Find("Canvas").transform);

            // Sprite[] todasSprites = Resources.LoadAll<Sprite>("leao");

            Sprite s1 = todasSprites[i];

            lm.GetComponent<Image>().sprite = s1;
        }
    }

    void embaralhaPartes()
    {
        // float numCelulas = numLinhas * numColunas;
        int[] novoArray = new int[(int)(numCelulas)];
        for(int i = 0; i<numCelulas; i++) novoArray[i] = i;
        int tmp;
        for(int i = 0; i<numCelulas; i++)
        {
            int r = Random.Range(i,10);
            tmp = novoArray[i];
            novoArray[i] = novoArray[r];
            novoArray[r] = tmp;
        }

        float linha, coluna;

        for(int i = 0; i<numCelulas; i++)
        {
            linha = novoArray[i] % (int)(numLinhas);
            coluna = novoArray[i] / (int)(numColunas);

            Vector3 posicaoCentro = new Vector3();
            posicaoCentro = GameObject.Find("ladoEsquerdo").transform.position;
            var g = GameObject.Find("Parte"+(i+1));
            Vector3 novaPosicao = new Vector3(
                posicaoCentro.x + lmLargura * (linha - (numLinhas - 1) / 2),
                posicaoCentro.y - lmAltura * (coluna - (numColunas - 1) / 2),
                posicaoCentro.z
            );
            g.transform.position = novaPosicao;
            g.GetComponent<DragAndDrop>().posicaoInicialPartes();
        }

    }

    void falaPlay()
    {
        GameObject.Find("totemPlay").GetComponent<tocadorPlay>().playPlay();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= 4 && !partesEmbaralhadas)
        {
            embaralhaPartes();
            falaPlay();
            partesEmbaralhadas = true;
        }
        if(partesEmbaralhadas)
        {

            if(!completou)
            {
                // Format the time as minutes and seconds (optional, but cleaner)
                string minutes = Mathf.Floor((timer-4) / 60).ToString("00");
                string seconds = Mathf.Floor((timer-4) % 60).ToString("00");

                // Update the UI text
                timerText.text = minutes + ":" + seconds;
                // checkSolucao();
            }

            if(checkSolucao() && !completou){
                GameObject.Find("totemVitoria").GetComponent<tocadorPlay>().playPlay();
                completou = true;
            }
        }
    }

    bool checkSolucao()
    {
        bool correct = true;
        for(int i = 0; i<numCelulas && correct; i++)
        {
            var g = GameObject.Find("Parte"+(i+1));
            bool currentCorrect = g.GetComponent<DragAndDrop>().isCorrect();

            correct &= currentCorrect;
        }
        return correct;
    }

    void Start()
    {
        numCelulas = numLinhas * numColunas;
        criarLocaisMarcados();
        criarPartes();
        tocadorInicio.instance.PlayAudio(inicioAudio, 1f);
        // embaralhaPartes();
    }
}
