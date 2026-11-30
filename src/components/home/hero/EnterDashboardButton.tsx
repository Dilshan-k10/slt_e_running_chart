import styles from './EnterDashboardButton.module.css'

interface EnterDashboardButtonProps {
  onEnter: () => void
}

/**
 * Skewed green "Enter Dashboard →" button. On hover a white panel sweeps
 * in from the left, the text turns blue and the arrow nudges right.
 */
export default function EnterDashboardButton({ onEnter }: EnterDashboardButtonProps) {
  return (
    // The entrance animation sits on this wrapper, so it never overrides the button's skew.
    <span className={styles.enter}>
      <button type="button" className={styles.btn} onClick={onEnter}>
        <span className={styles.label}>Enter Dashboard</span>
        <span className={styles.arrow} aria-hidden="true">
          →
        </span>
      </button>
    </span>
  )
}
