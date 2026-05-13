using System.Collections.Generic;
using UnityEngine;

public class StickmanRenderer : MonoBehaviour
{
    public enum Pose { Idle, Aim, Shoot, Die }

    [Header("Style")]
    public Color bodyColor = Color.black;
    public Color hatColor = new Color(0.35f, 0.2f, 0.1f);
    public Color gunColor = new Color(0.25f, 0.25f, 0.25f);
    public Color flashColor = new Color(1f, 0.85f, 0.2f);
    public Color bloodColor = new Color(0.75f, 0.05f, 0.05f);
    public float lineWidth = 0.09f;
    public float headRadius = 0.3f;
    public bool facingRight = true;

    LineRenderer head;
    LineRenderer body;
    LineRenderer leftArm;
    LineRenderer rightArm;
    LineRenderer leftLeg;
    LineRenderer rightLeg;
    LineRenderer hatBrim;
    LineRenderer hatCrown;
    LineRenderer holster;
    LineRenderer gun;
    LineRenderer flash;
    readonly List<LineRenderer> bloodLines = new();

    Pose currentPose = Pose.Idle;

    void Awake()
    {
        CreateAllParts();
        ApplyPose(Pose.Idle);
    }

    void CreateAllParts()
    {
        head = CreateLine("Head", 28, true, bodyColor, lineWidth);
        body = CreateLine("Body", 2, false, bodyColor, lineWidth);
        leftArm = CreateLine("LeftArm", 3, false, bodyColor, lineWidth);
        rightArm = CreateLine("RightArm", 3, false, bodyColor, lineWidth);
        leftLeg = CreateLine("LeftLeg", 3, false, bodyColor, lineWidth);
        rightLeg = CreateLine("RightLeg", 3, false, bodyColor, lineWidth);

        hatBrim = CreateLine("HatBrim", 2, false, hatColor, lineWidth * 1.4f);
        hatCrown = CreateLine("HatCrown", 5, false, hatColor, lineWidth * 1.2f);

        holster = CreateLine("Holster", 2, false, new Color(0.3f, 0.15f, 0.05f), lineWidth * 1.6f);
        holster.enabled = false;

        gun = CreateLine("Gun", 3, false, gunColor, lineWidth * 1.5f);
        gun.enabled = false;

        flash = CreateLine("Flash", 14, true, flashColor, lineWidth * 0.8f);
        flash.enabled = false;
    }

    LineRenderer CreateLine(string name, int pointCount, bool loop, Color c, float width)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.positionCount = pointCount;
        lr.loop = loop;
        lr.startWidth = width;
        lr.endWidth = width;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = c;
        lr.endColor = c;
        lr.numCapVertices = 4;
        lr.numCornerVertices = 4;
        return lr;
    }

    public void PlayIdle() { StopAllCoroutines(); ApplyPose(Pose.Idle); }
    public void PlayAim() { StopAllCoroutines(); ApplyPose(Pose.Aim); }
    public void PlayShoot() => StartCoroutine(ShootRoutine());
    public void PlayDie() => StartCoroutine(DieRoutine());

    System.Collections.IEnumerator ShootRoutine()
    {
        ApplyPose(Pose.Shoot);
        flash.enabled = true;
        yield return new WaitForSeconds(0.1f);
        flash.enabled = false;
    }

    System.Collections.IEnumerator DieRoutine()
    {
        ApplyPose(Pose.Die);
        SpawnBlood();
        float t = 0f;
        const float dur = 0.45f;
        float dirSign = facingRight ? -1f : 1f;
        Vector3 startRot = transform.localEulerAngles;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / dur);
            transform.localEulerAngles = startRot + new Vector3(0, 0, 90f * k * dirSign);
            yield return null;
        }
    }

    void SpawnBlood()
    {
        // Clean previous blood
        foreach (var b in bloodLines) if (b != null) Destroy(b.gameObject);
        bloodLines.Clear();

        for (int i = 0; i < 6; i++)
        {
            var b = CreateLine($"Blood{i}", 2, false, bloodColor, lineWidth * 0.7f);
            float angle = Random.Range(20f, 160f) * Mathf.Deg2Rad;
            float len = Random.Range(0.25f, 0.5f);
            Vector2 start = new Vector2(0, 1.3f);
            Vector2 end = start + new Vector2(Mathf.Cos(angle) * len, Mathf.Sin(angle) * len);
            b.SetPosition(0, start);
            b.SetPosition(1, end);
            bloodLines.Add(b);
        }
    }

    void ClearBlood()
    {
        foreach (var b in bloodLines) if (b != null) Destroy(b.gameObject);
        bloodLines.Clear();
    }

    void ApplyPose(Pose pose)
    {
        currentPose = pose;
        transform.localEulerAngles = Vector3.zero;
        if (pose != Pose.Die) ClearBlood();

        float dir = facingRight ? 1f : -1f;

        // Anchor points (local, hips at origin)
        Vector2 headCenter = new Vector2(0, 1.35f);
        Vector2 neck = new Vector2(0, 1.0f);
        Vector2 shoulder = new Vector2(0, 1.0f);
        Vector2 hips = Vector2.zero;

        Vector2 leftHand, rightHand;
        Vector2 leftElbow, rightElbow;
        Vector2 leftFoot, rightFoot;
        Vector2 leftKnee, rightKnee;

        gun.enabled = false;
        flash.enabled = false;
        holster.enabled = true;

        // Holster sur la hanche du côté pistolet
        Vector2 holsterTop = new Vector2(0.18f * dir, 0.1f);
        Vector2 holsterBottom = new Vector2(0.18f * dir, -0.18f);
        holster.SetPosition(0, holsterTop);
        holster.SetPosition(1, holsterBottom);

        switch (pose)
        {
            case Pose.Idle:
                leftElbow = new Vector2(-0.22f, 0.55f);
                leftHand = new Vector2(-0.25f, 0.2f);
                rightElbow = new Vector2(0.22f, 0.55f);
                rightHand = new Vector2(0.25f, 0.2f);
                leftKnee = new Vector2(-0.18f, -0.5f);
                leftFoot = new Vector2(-0.28f, -1.05f);
                rightKnee = new Vector2(0.18f, -0.5f);
                rightFoot = new Vector2(0.28f, -1.05f);
                break;

            case Pose.Aim:
                leftElbow = new Vector2(-0.3f * dir, 0.6f);
                leftHand = new Vector2(-0.35f * dir, 0.35f);
                rightElbow = new Vector2(0.3f * dir, 0.55f);
                rightHand = new Vector2(0.25f * dir, 0.2f); // près du holster
                leftKnee = new Vector2(-0.3f, -0.5f);
                leftFoot = new Vector2(-0.45f, -1.05f);
                rightKnee = new Vector2(0.3f, -0.5f);
                rightFoot = new Vector2(0.45f, -1.05f);
                break;

            case Pose.Shoot:
                leftElbow = new Vector2(-0.3f * dir, 0.65f);
                leftHand = new Vector2(-0.4f * dir, 0.35f);
                rightElbow = new Vector2(0.5f * dir, 1.0f);
                rightHand = new Vector2(0.95f * dir, 1.05f);
                leftKnee = new Vector2(-0.3f, -0.5f);
                leftFoot = new Vector2(-0.45f, -1.05f);
                rightKnee = new Vector2(0.3f, -0.5f);
                rightFoot = new Vector2(0.45f, -1.05f);

                gun.enabled = true;
                Vector2 gunBase = rightHand;
                Vector2 gunMid = rightHand + new Vector2(0.15f * dir, 0.05f);
                Vector2 gunTip = rightHand + new Vector2(0.35f * dir, 0.05f);
                gun.SetPosition(0, gunBase);
                gun.SetPosition(1, gunMid);
                gun.SetPosition(2, gunTip);
                DrawStar(flash, gunTip + new Vector2(0.1f * dir, 0), 0.18f, 7);
                break;

            case Pose.Die:
            default:
                leftElbow = new Vector2(-0.35f, 0.7f);
                leftHand = new Vector2(-0.6f, 0.95f);
                rightElbow = new Vector2(0.35f, 0.7f);
                rightHand = new Vector2(0.6f, 0.95f);
                leftKnee = new Vector2(-0.25f, -0.5f);
                leftFoot = new Vector2(-0.35f, -1.05f);
                rightKnee = new Vector2(0.25f, -0.5f);
                rightFoot = new Vector2(0.35f, -1.05f);
                holster.enabled = false;
                break;
        }

        // Body / head
        DrawCircle(head, headCenter, headRadius);
        body.SetPosition(0, neck);
        body.SetPosition(1, hips);

        // Arms with elbow (3 points)
        leftArm.SetPosition(0, shoulder);
        leftArm.SetPosition(1, leftElbow);
        leftArm.SetPosition(2, leftHand);
        rightArm.SetPosition(0, shoulder);
        rightArm.SetPosition(1, rightElbow);
        rightArm.SetPosition(2, rightHand);

        // Legs with knee (3 points)
        leftLeg.SetPosition(0, hips);
        leftLeg.SetPosition(1, leftKnee);
        leftLeg.SetPosition(2, leftFoot);
        rightLeg.SetPosition(0, hips);
        rightLeg.SetPosition(1, rightKnee);
        rightLeg.SetPosition(2, rightFoot);

        // Cowboy hat
        Vector2 hatBase = headCenter + new Vector2(0, headRadius * 0.6f);
        float brimWidth = headRadius * 1.5f;
        hatBrim.SetPosition(0, hatBase + new Vector2(-brimWidth, 0));
        hatBrim.SetPosition(1, hatBase + new Vector2(brimWidth, 0));
        float crownH = headRadius * 0.7f;
        float crownW = headRadius * 0.7f;
        hatCrown.SetPosition(0, hatBase + new Vector2(-crownW, 0));
        hatCrown.SetPosition(1, hatBase + new Vector2(-crownW, crownH));
        hatCrown.SetPosition(2, hatBase + new Vector2(0, crownH * 1.05f));
        hatCrown.SetPosition(3, hatBase + new Vector2(crownW, crownH));
        hatCrown.SetPosition(4, hatBase + new Vector2(crownW, 0));
    }

    void DrawCircle(LineRenderer lr, Vector2 center, float radius)
    {
        int n = lr.positionCount;
        for (int i = 0; i < n; i++)
        {
            float a = (i / (float)n) * Mathf.PI * 2f;
            lr.SetPosition(i, new Vector3(center.x + Mathf.Cos(a) * radius,
                                          center.y + Mathf.Sin(a) * radius, 0));
        }
    }

    void DrawStar(LineRenderer lr, Vector2 center, float radius, int spikes)
    {
        int n = lr.positionCount;
        for (int i = 0; i < n; i++)
        {
            float a = (i / (float)n) * Mathf.PI * 2f;
            float r = (i % 2 == 0) ? radius : radius * 0.45f;
            lr.SetPosition(i, new Vector3(center.x + Mathf.Cos(a) * r,
                                          center.y + Mathf.Sin(a) * r, 0));
        }
    }

    public void SetColor(Color c)
    {
        bodyColor = c;
        ApplyColor(head, c);
        ApplyColor(body, c);
        ApplyColor(leftArm, c);
        ApplyColor(rightArm, c);
        ApplyColor(leftLeg, c);
        ApplyColor(rightLeg, c);
    }

    static void ApplyColor(LineRenderer lr, Color c)
    {
        if (lr == null) return;
        lr.startColor = c;
        lr.endColor = c;
    }
}
