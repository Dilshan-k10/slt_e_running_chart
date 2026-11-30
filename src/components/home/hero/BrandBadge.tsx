import { CarIcon } from './icons'
import styles from './BrandBadge.module.css'

/** Glass icon tile + portal name, top-left of the hero. */
export default function BrandBadge() {
  return (
    <div className={styles.badge}>
      <span className={styles.tile}>
        <CarIcon className={styles.icon} />
      </span>
      e-Running Chart Portal
    </div>
  )
}
