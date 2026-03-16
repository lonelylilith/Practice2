using System;
using UnityEditor;
using UnityEngine;


[RequireComponent (typeof(Rigidbody))]
public class Gilder : MonoBehaviour
{
    [SerializeField] private Transform _wingCP;

    [Header("Плотность воздуха")]
    [SerializeField] private float _airDensity = 1.225f;

    [Header("Аэродиномические характеристики крыла")]
    [SerializeField] private float _wingArea = 1.5f;
    [SerializeField] private float _wingAspect = 8.0f;

    [SerializeField] private float _wingCDD = 0.02f;

    [SerializeField] private float _wingClaplha = 5.5f;

    private Rigidbody _rigidbody;


    private Vector3 _vPoint;
    private Vector3 _worldVelocity;
    private float _speadMS;
    private float _alphaRad;

    private float _cl, _cd, _qDyn, _lMag, _dMag, _qlidek;
    private bool IsGround;
    private float _startPosition;
    
    private JetEngine _jetEngine;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        
        if (_jetEngine == null)
        {
            _jetEngine = GetComponent<JetEngine>();
        }
    }


    private void FixedUpdate()
    {
 

        if (transform.position.y - 0.5f > _startPosition && IsGround)
        {
            //_wingCP.localEulerAngles = new Vector3(0, 180, 0);
        }
        
        _vPoint = _rigidbody.GetPointVelocity(_wingCP.position);
        _speadMS = _vPoint.magnitude;

        Vector3 flowDir = (-_vPoint).normalized;
        Vector3 xChord = _wingCP.forward;
        Vector3 zUP = _wingCP.up;
        Vector3 ySpan = _wingCP.right;


        float flowX = Vector3.Dot(lhs:flowDir, rhs:xChord);
        float flowZ = Vector3.Dot(lhs:flowDir, rhs:zUP);
        _alphaRad = Mathf.Atan2(y: flowZ, flowX);

        _cl = _wingClaplha * _alphaRad;
        _cd = _wingCDD + _cl * _cl / (Mathf.PI*_wingAspect * 0.85f);


        _qDyn = 0.5f * _airDensity * _speadMS * _speadMS;
        _lMag = _qDyn * _wingArea * _cl;
        _dMag = _qDyn * _wingArea * _cd;


        Vector3 Ddir = -flowDir;


        Vector3 liftDir = Vector3.Cross(lhs: flowDir, rhs:ySpan);
        liftDir.Normalize();
        

        Vector3 L = _lMag * liftDir;
        Vector3 D = _dMag * Ddir;


        _rigidbody.AddForceAtPosition(L + D, _wingCP.position, ForceMode.Force);



    }

    private void StepOne()
    {
        Vector3 xChord = _wingCP.forward;
        Vector3 zUP = _wingCP.up;

        Vector3 flowDir = _speadMS > 0 ? _worldVelocity.normalized : _wingCP.forward;


        float flowX = Vector3.Dot(lhs: flowDir, rhs: xChord);
        float flowZ = Vector3.Dot(lhs: flowDir, rhs: zUP);

        _alphaRad = Mathf.Atan2(y: flowZ, flowX);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            _startPosition = transform.position.y;
            IsGround = true;
        }
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(5, 5, 190, 275), "");

        GUIStyle headerStyle = new GUIStyle
        {
            fontSize = 14,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            normal = new GUIStyleState { textColor = new Color(1, 0.5f, 0) }
        };

        GUI.Label(new Rect(5, 5, 190, 20), "ТЕЛЕМЕТРИЯ ПОЛЕТА", headerStyle);

        EditorGUI.DrawRect(new Rect(10, 25, 180, 1), new Color(1, 0.5f, 0, 0.5f));

        GUILayout.BeginArea(new Rect(10, 30, 180, 240));

        GUIStyle sectionStyle = new GUIStyle
        {
            fontSize = 12,
            fontStyle = FontStyle.Bold,
            normal = new GUIStyleState { textColor = Color.yellow },
            alignment = TextAnchor.MiddleLeft,
            margin = new RectOffset(2, 0, 2, 2)
        };

        GUIStyle valueStyle = new GUIStyle
        {
            fontSize = 10,
            normal = new GUIStyleState { textColor = Color.cyan },
            alignment = TextAnchor.MiddleRight
        };

        GUIStyle labelStyle = new GUIStyle
        {
            fontSize = 10,
            normal = new GUIStyleState { textColor = Color.white },
            alignment = TextAnchor.MiddleLeft
        };

        GUILayout.Label("ОБЩИЕ", sectionStyle);

        GUILayout.BeginHorizontal();
        GUILayout.Label("Скорость:", labelStyle, GUILayout.Width(70));
        GUILayout.Label($"<color=cyan>{_speadMS:F0} м/с | {(int)(_speadMS * 3.6f)} км/ч</color>", valueStyle, GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Высота:", labelStyle, GUILayout.Width(70));
        GUILayout.Label($"{transform.position.y:F0} м", valueStyle, GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Верт. скор.:", labelStyle, GUILayout.Width(70));
        GUILayout.Label($"{_rigidbody.linearVelocity.y:F1} м/с", valueStyle, GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.Space(5);
        EditorGUI.DrawRect(new Rect(0, GUILayoutUtility.GetLastRect().y + 2, 180, 1), new Color(0.5f, 0.5f, 0.5f, 0.3f));
        GUILayout.Space(5);

        GUILayout.Label("АЭРОДИНАМИКА", sectionStyle);

        GUILayout.BeginHorizontal();
        GUILayout.Label("Угол атаки:", labelStyle, GUILayout.Width(70));
        GUILayout.Label($"{_alphaRad * Mathf.Rad2Deg:F0}°", valueStyle, GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Cl:", labelStyle, GUILayout.Width(70));
        GUILayout.Label($"{_cl:F2}", valueStyle, GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Cd:", labelStyle, GUILayout.Width(70));
        GUILayout.Label($"{_cd:F3}", valueStyle, GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Качество:", labelStyle, GUILayout.Width(70));
        GUILayout.Label($"{_qlidek:F1}", valueStyle, GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Подъемная:", labelStyle, GUILayout.Width(70));
        GUILayout.Label($"{(int)_lMag / 1000}k H", valueStyle, GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Сопротивление:", labelStyle, GUILayout.Width(70));
        GUILayout.Label($"{(int)_dMag / 1000}k H", valueStyle, GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Напор:", labelStyle, GUILayout.Width(70));
        GUILayout.Label($"{(int)_qDyn / 1000}k Па", valueStyle, GUILayout.Width(100));
        GUILayout.EndHorizontal();

        GUILayout.Space(5);
        EditorGUI.DrawRect(new Rect(0, GUILayoutUtility.GetLastRect().y + 2, 180, 1), new Color(0.5f, 0.5f, 0.5f, 0.3f));
        GUILayout.Space(5);

        if (_jetEngine != null)
        {
            GUILayout.Label("ДВИГАТЕЛЬ", sectionStyle);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Режим:", labelStyle, GUILayout.Width(70));

            string throttleText = _jetEngine._throttle01.ToString("P0");
            if (_jetEngine._afterBurner)
            {
                GUILayout.Label($"<color=red>{throttleText}</color>", valueStyle, GUILayout.Width(100));
            }
            else
            {
                GUILayout.Label(throttleText, valueStyle, GUILayout.Width(100));
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Тяга:", labelStyle, GUILayout.Width(70));

            float thrustPercent = _jetEngine._lastAppliedThrust / 100000f;
            string thrustColor = thrustPercent > 0.8f ? "red" : (thrustPercent > 0.4f ? "yellow" : "cyan");
            GUILayout.Label($"<color={thrustColor}>{(int)_jetEngine._lastAppliedThrust / 1000}k H</color>", valueStyle, GUILayout.Width(100));
            GUILayout.EndHorizontal();

            float thrustBarWidth = 100 * thrustPercent;
            EditorGUI.DrawRect(new Rect(80, GUILayoutUtility.GetLastRect().y + 2, thrustBarWidth, 3),
                thrustPercent > 0.8f ? Color.red : (thrustPercent > 0.4f ? Color.yellow : Color.cyan));
        }

        GUILayout.EndArea();

        Handles.color = new Color(1, 0.5f, 0, 0.5f);
        Handles.DrawWireCube(new Vector3(100, 140, 0), new Vector3(195, 280, 0));
    }

}