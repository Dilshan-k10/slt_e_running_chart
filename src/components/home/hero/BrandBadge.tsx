import sltLogo from '../../../assets/slt-logo.png'
import styles from './BrandBadge.module.css'

export default function BrandBadge() {
  return (
    <div className={styles.badge}>
      <img
        className={styles.logo}
        src={sltLogo}
        alt="SLT-MOBITEL – The Connection"
        width={1907}
        height={748}
        decoding="async"
      />
    </div>
  )
}
