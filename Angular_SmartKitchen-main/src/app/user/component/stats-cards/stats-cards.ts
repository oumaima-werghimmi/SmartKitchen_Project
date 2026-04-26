import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { StatCard } from '../../user-dashboard.model';

@Component({
  selector: 'app-stats-cards',
  imports: [],
  templateUrl: './stats-cards.html',
  styleUrl: './stats-cards.css',
})
export class StatsCards {
 stats: StatCard[] = [
    {
      id: 'recipes',
      title: 'Recettes créées',
      value: 248,
      icon: '🍳',
      color: '#FF6B6B',
      gradient: 'linear-gradient(135deg, #FF6B6B, #FF8E8E)',
      trend: 12,
      trendDirection: 'up',
      subtitle: 'Ce mois-ci',
      chart: [20, 35, 25, 40, 30, 50, 45]
    },
    {
      id: 'ingredients',
      title: 'Ingrédients',
      value: 156,
      icon: '🥕',
      color: '#4ECDC4',
      gradient: 'linear-gradient(135deg, #4ECDC4, #6EE7E7)',
      trend: 5,
      trendDirection: 'up',
      subtitle: 'En stock',
      chart: [30, 45, 35, 50, 40, 55, 48]
    },
    {
      id: 'expiring',
      title: 'À expirer',
      value: 7,
      icon: '⚠️',
      color: '#FFD93D',
      gradient: 'linear-gradient(135deg, #FFD93D, #FFE566)',
      trend: 2,
      trendDirection: 'down',
      subtitle: 'Cette semaine',
      chart: [10, 8, 9, 7, 6, 8, 7]
    },
    {
      id: 'planned',
      title: 'Repas planifiés',
      value: 21,
      icon: '📅',
      color: '#A8E6CF',
      gradient: 'linear-gradient(135deg, #A8E6CF, #B8F2E6)',
      trend: 8,
      trendDirection: 'up',
      subtitle: 'Cette semaine',
      chart: [15, 18, 22, 25, 23, 21, 24]
    }
  ];
   // Pour les animations
  hoveredCard: string | null = null;

  // Pourcentage d'augmentation
  getTrendIcon(trend: number, direction: 'up' | 'down'): string {
    if (direction === 'up') {
      return trend > 0 ? '📈' : '📉';
    }
    return trend > 0 ? '📉' : '📈';
  }

  getTrendClass(trend: number, direction: 'up' | 'down'): string {
    if (direction === 'up') {
      return trend > 0 ? 'trend-up' : 'trend-down';
    }
    return trend > 0 ? 'trend-down' : 'trend-up';
  }
}
