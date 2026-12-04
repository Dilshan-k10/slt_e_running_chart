import { FEATURES } from '../../../constants/features'
import FeatureCard from './FeatureCard'
import styles from './FeatureStrip.module.css'

export default function FeatureStrip() {
  return (
    <ul className={styles.strip}>
      {FEATURES.map((feature, i) => (
        <FeatureCard key={feature.id} feature={feature} index={i} />
      ))}
    </ul>
  )
}
