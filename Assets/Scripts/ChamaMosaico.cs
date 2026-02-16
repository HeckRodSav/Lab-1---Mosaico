using UnityEngine;
using UnityEngine.SceneManagement;

public class chamaMosaico : MonoBehaviour
{
	bool primeira;
	float t;

	void Start()
	{
		primeira = true;
		t = 0;
	}

	void Update()
	{
		t += Time.deltaTime;
		if(t > 46 && primeira)
		{
			primeira = false;
			SceneManager.LoadScene("MosaicoAudios");
		}
	}
}
