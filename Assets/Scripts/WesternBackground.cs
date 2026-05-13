using UnityEngine;

public class WesternBackground : MonoBehaviour
{
    public Color skyTop = new Color(0.98f, 0.75f, 0.45f);
    public Color skyBottom = new Color(0.95f, 0.55f, 0.3f);
    public Color groundColor = new Color(0.55f, 0.35f, 0.18f);
    public Color sunColor = new Color(1f, 0.9f, 0.55f);
    public Color silhouetteColor = new Color(0.15f, 0.1f, 0.08f);

    void Awake()
    {
        BuildSky();
        BuildSun();
        BuildHorizon();
        BuildGround();
        BuildSilhouettes();
    }

    void BuildSky()
    {
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        DestroyImmediate(quad.GetComponent<Collider>());
        quad.name = "Sky";
        quad.transform.SetParent(transform, false);
        quad.transform.localScale = new Vector3(40, 12, 1);
        quad.transform.localPosition = new Vector3(0, 1, 5);

        var mat = new Material(Shader.Find("Unlit/Color"));
        mat.color = skyTop;
        quad.GetComponent<MeshRenderer>().material = mat;
    }

    void BuildSun()
    {
        var go = new GameObject("Sun");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(2.5f, 2.2f, 4);
        var lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.positionCount = 32;
        lr.loop = true;
        lr.startWidth = 0.15f;
        lr.endWidth = 0.15f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = sunColor;
        lr.endColor = sunColor;
        float r = 0.8f;
        for (int i = 0; i < 32; i++)
        {
            float a = i / 32f * Mathf.PI * 2f;
            lr.SetPosition(i, new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0));
        }
    }

    void BuildHorizon()
    {
        var go = new GameObject("Horizon");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0, -1.6f, 3);
        var lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.positionCount = 2;
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        Color line = new Color(0.3f, 0.18f, 0.1f);
        lr.startColor = line;
        lr.endColor = line;
        lr.SetPosition(0, new Vector3(-20, 0, 0));
        lr.SetPosition(1, new Vector3(20, 0, 0));
    }

    void BuildGround()
    {
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        DestroyImmediate(quad.GetComponent<Collider>());
        quad.name = "Ground";
        quad.transform.SetParent(transform, false);
        quad.transform.localScale = new Vector3(40, 6, 1);
        quad.transform.localPosition = new Vector3(0, -4.6f, 4);

        var mat = new Material(Shader.Find("Unlit/Color"));
        mat.color = groundColor;
        quad.GetComponent<MeshRenderer>().material = mat;
    }

    void BuildSilhouettes()
    {
        // Cactus à gauche
        DrawCactus(new Vector3(-6.5f, -1.6f, 2));
        // Tombstone derrière
        DrawTombstone(new Vector3(-1.8f, -1.5f, 2.5f));
        DrawTombstone(new Vector3(1.5f, -1.55f, 2.5f));
        // Cactus à droite
        DrawCactus(new Vector3(6.2f, -1.6f, 2));
    }

    void DrawCactus(Vector3 pos)
    {
        var go = new GameObject("Cactus");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = pos;
        var lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.positionCount = 9;
        lr.startWidth = 0.18f;
        lr.endWidth = 0.18f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        Color c = new Color(0.2f, 0.35f, 0.18f);
        lr.startColor = c;
        lr.endColor = c;
        lr.numCapVertices = 4;
        lr.numCornerVertices = 4;
        lr.SetPosition(0, new Vector3(0, 0, 0));
        lr.SetPosition(1, new Vector3(0, 1.5f, 0));
        // bras gauche
        lr.SetPosition(2, new Vector3(0, 0.9f, 0));
        lr.SetPosition(3, new Vector3(-0.4f, 0.9f, 0));
        lr.SetPosition(4, new Vector3(-0.4f, 1.3f, 0));
        lr.SetPosition(5, new Vector3(-0.4f, 0.9f, 0));
        // retour + bras droit
        lr.SetPosition(6, new Vector3(0, 0.9f, 0));
        lr.SetPosition(7, new Vector3(0.4f, 0.9f, 0));
        lr.SetPosition(8, new Vector3(0.4f, 1.2f, 0));
    }

    void DrawTombstone(Vector3 pos)
    {
        var go = new GameObject("Tombstone");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = pos;
        var lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.positionCount = 12;
        lr.loop = false;
        lr.startWidth = 0.07f;
        lr.endWidth = 0.07f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = silhouetteColor;
        lr.endColor = silhouetteColor;
        float w = 0.35f;
        float h = 0.7f;
        // Demi-cercle haut
        Vector3 topL = new Vector3(-w, h * 0.6f, 0);
        Vector3 topR = new Vector3(w, h * 0.6f, 0);
        lr.SetPosition(0, new Vector3(-w, 0, 0));
        lr.SetPosition(1, topL);
        int arc = 8;
        for (int i = 1; i < arc; i++)
        {
            float t = i / (float)arc;
            float a = Mathf.PI * (1f - t);
            float ax = Mathf.Cos(a) * w;
            float ay = topL.y + Mathf.Sin(a) * w * 0.6f;
            lr.SetPosition(1 + i, new Vector3(ax, ay, 0));
        }
        lr.SetPosition(10, topR);
        lr.SetPosition(11, new Vector3(w, 0, 0));
    }
}
