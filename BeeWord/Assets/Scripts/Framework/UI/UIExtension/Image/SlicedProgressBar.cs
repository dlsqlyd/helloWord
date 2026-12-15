using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[AddComponentMenu("UI/Sliced Progress Bar", 12)]
public class SlicedProgressBar : MonoBehaviour
{
    public enum FillDirection
    {
        LeftToRight,
        RightToLeft,
        BottomToTop,
        TopToBottom
    }

    [SerializeField]
    private ImageEx m_FillImage;

    [SerializeField]
    private FillDirection m_Direction = FillDirection.LeftToRight;

    [Range(0f, 1f)]
    [SerializeField]
    private float m_Value = 1f;

    public ImageEx fillImage
    {
        get
        {
            return m_FillImage;
        }
        set
        {
            m_FillImage = value;
            Apply();
        }
    }

    public FillDirection direction
    {
        get
        {
            return m_Direction;
        }
        set
        {
            if (m_Direction == value)
            {
                return;
            }

            m_Direction = value;
            Apply();
        }
    }

    public float value
    {
        get
        {
            return m_Value;
        }
        set
        {
            float newValue = Mathf.Clamp01(value);
            if (Mathf.Approximately(m_Value, newValue))
            {
                return;
            }

            m_Value = newValue;
            if (m_FillImage != null)
            {
                m_FillImage.fillAmount = m_Value;
            }
        }
    }

    private void Reset()
    {
        m_FillImage = GetComponent<ImageEx>();
        Apply();
    }

    private void Awake()
    {
        Apply();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        m_Value = Mathf.Clamp01(m_Value);
        Apply();
    }
#endif

    [ContextMenu("Apply")]
    public void Apply()
    {
        if (m_FillImage == null)
        {
            return;
        }

        m_FillImage.type = Image.Type.Filled;
        m_FillImage.slicedClipMode = true;
        m_FillImage.fillAmount = m_Value;

        switch (m_Direction)
        {
            case FillDirection.RightToLeft:
                m_FillImage.fillMethod = Image.FillMethod.Horizontal;
                m_FillImage.fillOrigin = (int)Image.OriginHorizontal.Right;
                break;
            case FillDirection.BottomToTop:
                m_FillImage.fillMethod = Image.FillMethod.Vertical;
                m_FillImage.fillOrigin = (int)Image.OriginVertical.Bottom;
                break;
            case FillDirection.TopToBottom:
                m_FillImage.fillMethod = Image.FillMethod.Vertical;
                m_FillImage.fillOrigin = (int)Image.OriginVertical.Top;
                break;
            default:
                m_FillImage.fillMethod = Image.FillMethod.Horizontal;
                m_FillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
                break;
        }
    }
}
