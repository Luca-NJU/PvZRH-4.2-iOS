using Towards = Corner.Towards;
using UnityEngine;

public class Corner : MonoBehaviour
{
    public Corner next;
    public bool jump;
    public bool turn;
    public bool road;

	public enum Towards
	{
		right = 180,
		left = 0
	}

	// The newer board backgrounds serialize grid anchors using these coordinate names.
	[SerializeField] private int theColumn = -1;
	[SerializeField] private int theRow = -1;

	internal bool HasLayoutCell => theColumn >= 0 && theRow >= 0;
	internal int LayoutColumn { get => theColumn; set => theColumn = value; }
	internal int LayoutRow { get => theRow; set => theRow = value; }

	public int row;

	public int targetRow;

	public int targetRow2 = -1;

	public bool forHypono;

	public Towards towards;

	public bool lookAnotherSide;

	private void OnTriggerStay2D(Collider2D collision)
	{
		if (HasLayoutCell || !collision.TryGetComponent<Zombie>(out var component) || component.isChangingRow)
		{
			return;
		}
		if (!forHypono)
		{
			if (component.theZombieRow != row || component.isMindControlled || !(Mathf.Abs(component.shadow.transform.position.x - base.transform.position.x) < 1.5f))
			{
				return;
			}
			if (lookAnotherSide)
			{
				float x = base.transform.GetChild(0).transform.position.x;
				Vector3 position = component.shadow.transform.position;
				component.transform.rotation = Quaternion.Euler(0f, (float)towards, 0f);
				component.AdjustPosition(component.gameObject, new Vector3(x, position.y, position.z));
			}
			if (targetRow2 != -1)
			{
				if (Random.Range(0, 2) == 1)
				{
					component.ChangeRow(targetRow);
				}
				else
				{
					component.ChangeRow(targetRow2);
				}
			}
			else
			{
				component.ChangeRow(targetRow);
			}
		}
		else
		{
			if (component.theZombieRow != row || !component.isMindControlled || !(Mathf.Abs(component.shadow.transform.position.x - base.transform.position.x) < 1.5f))
			{
				return;
			}
			if (lookAnotherSide)
			{
				float x2 = base.transform.GetChild(0).transform.position.x;
				Vector3 position2 = component.shadow.transform.position;
				component.transform.rotation = Quaternion.Euler(0f, (float)towards, 0f);
				component.AdjustPosition(component.gameObject, new Vector3(x2, position2.y, position2.z));
			}
			if (targetRow2 != -1)
			{
				if (Random.Range(0, 2) == 1)
				{
					component.ChangeRow(targetRow);
				}
				else
				{
					component.ChangeRow(targetRow2);
				}
			}
			else
			{
				component.ChangeRow(targetRow);
			}
		}
	}

    public void Die()
    {
        if (gameObject != null) Destroy(gameObject);
    }

    public void SetPosition()
    {
        int col = HasLayoutCell ? LayoutColumn : 0;
        int r = HasLayoutCell ? LayoutRow : row;
        float x = Lawnf.GetBoxXFromColumn(col);
        float y = Lawnf.GetBoxYFromRow(r);
        transform.position = new Vector3(x, y, transform.position.z);
    }
}
