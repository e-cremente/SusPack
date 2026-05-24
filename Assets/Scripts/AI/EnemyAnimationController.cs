using UnityEngine;

namespace AI
{
    [RequireComponent(typeof(Animator))]
    public class EnemyAnimationController : MonoBehaviour
    {
        #region Public Variables
        #endregion
        #region Private Variables

        [SerializeField]
        private EnemyAI enemyAI;

        private Animator animator = null;
        
        [SerializeField]
        private string moveSpeedFloatParamName = "Move Speed";
        private int? _moveSpeedFloatParam = null;
        
        [SerializeField, Min(0f)]
        private float moveSpeedReachTime = 0.025f;
        #endregion
        #region Private Properties
        
        private int moveSpeedFloatParam
        {
            get
            {
                if(
                    _moveSpeedFloatParam == null ||
                    !_moveSpeedFloatParam.HasValue
                )
                    _moveSpeedFloatParam = Animator.StringToHash(moveSpeedFloatParamName);

                return _moveSpeedFloatParam.Value;
            }
        }
        #endregion
        #region Lifecycle

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        private void Update()
        {
            animator.SetFloat(moveSpeedFloatParam, enemyAI.agent.speed, moveSpeedReachTime, Time.deltaTime);
        }
        #endregion
        #region Public Methods

        #endregion
        #region Private Methods

        #endregion
    }
}
