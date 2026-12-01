import { FEATURES } from '../../../constants/features'
import FeatureCard from './FeatureCard'
import styles from './FeatureStrip.module.css'

/**
 * Grid of the 6 glass feature cards. Cards fly in one after another,
 * then a shine sweeps across each.
 */
export default function FeatureStrip() {
  return (
    <ul className={styles.strip}>
      {FEATURES.map((feature, i) => (
        <FeatureCard key={feature.id} feature={feature} index={i} />
      ))}
    </ul>
  )
}
