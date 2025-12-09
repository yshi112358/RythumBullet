using UnityEngine;
using Project.Player;

namespace Project.Player.Bullet
{
    public class PlayerBulletReticle : MonoBehaviour
    {

        [SerializeField] private Transform rayOrigin;

        private PlayerMove playerMove;
        private Transform playerTransform;

        [Header("Ray Visualization")]
        [SerializeField] private bool _drawRay = true;
        [SerializeField] private Color _rayColor = Color.yellow;
        [SerializeField] private bool _useLineRenderer = false;
        private LineRenderer _lineRenderer;

        private void Awake()
        {
            playerMove = GetComponentInParent<PlayerMove>();
            if (playerMove != null)
            {
                playerTransform = playerMove.transform;
            }
            else
            {
                Debug.LogError("PlayerMove not found");
            }

            if (rayOrigin == null && playerMove != null)
            {
                rayOrigin = playerMove.transform;
            }

            if (_useLineRenderer)
            {
                _lineRenderer = GetComponent<LineRenderer>();
                if (_lineRenderer == null)
                {
                    _lineRenderer = gameObject.AddComponent<LineRenderer>();
                }
                _lineRenderer.positionCount = 2;
                _lineRenderer.startWidth = 0.025f;
                _lineRenderer.endWidth = 0.025f;
                if (_lineRenderer.material == null)
                {
                    var mat = new Material(Shader.Find("Sprites/Default"));
                    mat.color = _rayColor;
                    _lineRenderer.material = mat;
                }
                _lineRenderer.startColor = _rayColor;
                _lineRenderer.endColor = _rayColor;
            }
        }

        private void Update()
        {
            if (playerMove == null || playerTransform == null || rayOrigin == null)
            {
                return;
            }

            RaycastHit2D hit = Physics2D.Raycast(rayOrigin.position, Vector2.up);

            Vector2 targetPos;
            if (hit.collider != null && hit.collider.gameObject.CompareTag("Enemy"))
            {
                targetPos = new Vector2(playerTransform.position.x, hit.collider.transform.position.y);
            }
            else
            {
                targetPos = new Vector2(playerTransform.position.x, playerMove.UpperRight.y);
            }

            transform.position = targetPos;

            // Visualize ray upward from rayOrigin to the decided Y (targetPos.y)
            if (_drawRay)
            {
                Vector3 start = rayOrigin.position;
                Vector3 end = new Vector3(playerTransform.position.x, targetPos.y, start.z);
                Debug.DrawLine(start, end, _rayColor);

                if (_useLineRenderer && _lineRenderer != null)
                {
                    _lineRenderer.startColor = _rayColor;
                    _lineRenderer.endColor = _rayColor;
                    _lineRenderer.SetPosition(0, start);
                    _lineRenderer.SetPosition(1, end);
                    _lineRenderer.enabled = true;
                }
            }
            else if (_useLineRenderer && _lineRenderer != null)
            {
                _lineRenderer.enabled = false;
            }
        }
    }
}