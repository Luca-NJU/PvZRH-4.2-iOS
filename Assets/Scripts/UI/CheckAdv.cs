using UnityEngine;

public class CheckAdv : MonoBehaviour
{
	private int theLevel;

	private void Start()
	{
		if (transform.childCount <= 1 || !transform.GetChild(1).TryGetComponent<Advanture_Btn>(out var button))
			return;
		theLevel = button.buttonNumber;
	}
}
