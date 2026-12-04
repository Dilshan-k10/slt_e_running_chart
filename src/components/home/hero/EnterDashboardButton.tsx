import styles from './EnterDashboardButton.module.css'

interface EnterDashboardButtonProps {
  onEnter: () => void
}

export default function EnterDashboardButton({ onEnter }: EnterDashboardButtonProps) {
  return (
    // The entrance animation sits on this wrapper, so it never overrides the button's skew.
    <span className={styles.enter}>
      <button type="button" className={styles.btn} onClick={onEnter}>
        <span className={styles.label}>View Dashboard</span>
        <span className={styles.arrow} aria-hidden="true">
          →
        </span>
      </button>
    </span>
  )
}
