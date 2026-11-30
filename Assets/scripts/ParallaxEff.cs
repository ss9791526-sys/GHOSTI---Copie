using UnityEngine;

public class ParallaxEff : MonoBehaviour
{
    [Header("Type 1 Effect")]
    public bool Is1;

    [Range(0, 1)]
    public float YBackGUpDownMul;
    public float MaxYLength;
    private float length;
    private float startPos;
    public GameObject Cam;
    [SerializeField] private Vector2 parallaxEffVal;

    [Header("Type 2 Effect")]
    public bool Is2;
    [SerializeField] private Vector2 parallexEffMult;
    private Transform CamTran;
    private Vector3 lastCamPos;
    private float TextSizeX, TextSizeY;

    private void Start()
    {
        if (Is1)
        {
            startPos = transform.position.x;
            length = GetComponent<SpriteRenderer>().bounds.size.x;
        }

        //-------------Type 2 Section---------------

        if (Is2)
        {
            CamTran = Camera.main.transform;
            lastCamPos = CamTran.position;
            Sprite sprite = GetComponent<SpriteRenderer>().sprite;
            Texture2D texture = sprite.texture;
            TextSizeX = texture.width / sprite.pixelsPerUnit;
            TextSizeY = texture.height / sprite.pixelsPerUnit;
        }
    }
    GameObject MC;
    public float rbVel;
    private void Update()
    {
        MC = PlayerManager.instance.GetMC();
        if(MC != null) rbVel = PlayerManager.instance.GetPoolObjectInGameData(MC).rb.linearVelocity.y;

    }

    float yVelocityRef;
    private void FixedUpdate()
    {
        if (Is1)
        {
            float Leng = Cam.transform.position.x * (1 * parallaxEffVal.x);
            float DisX = Cam.transform.position.x * parallaxEffVal.x;
            float DisY = Cam.transform.position.y * parallaxEffVal.y;

            float Velocity = rbVel;
            if (rbVel > MaxYLength)
                Velocity = MaxYLength;
            if (rbVel < -MaxYLength)
                Velocity = -MaxYLength;

            transform.position = new Vector3(startPos + DisX, transform.position.y, transform.position.z);

            float targetY = (Velocity * YBackGUpDownMul) * -1;
            float SmoothY = Mathf.SmoothDamp(transform.localPosition.y, targetY, ref yVelocityRef, .2f);
            transform.localPosition = new Vector3(transform.localPosition.x, SmoothY, transform.localPosition.z);

            if (Leng > startPos + length)
                startPos += length;
            else if (Leng < startPos - length)
                startPos -= length;
        }
    }

    private void LateUpdate()
    {
        if (Is2)
        {
            Vector3 deltaMov = CamTran.position - lastCamPos;
            transform.position += new Vector3(deltaMov.x + parallexEffMult.x, deltaMov.y + parallexEffMult.y);
            lastCamPos = CamTran.position;

            if (Mathf.Abs(CamTran.position.x - transform.position.x) >= TextSizeX)
            {
                float offSet = (CamTran.position.x - transform.position.x) % TextSizeX;
                transform.position = new Vector3(CamTran.position.x + offSet, transform.position.y);
            }
            if (Mathf.Abs(CamTran.position.y - transform.position.y) >= TextSizeY)
            {
                float offSet = (CamTran.position.y - transform.position.y) % TextSizeY;
                transform.position = new Vector3(CamTran.position.y + offSet, transform.position.y);
            }
        }
    }
}
