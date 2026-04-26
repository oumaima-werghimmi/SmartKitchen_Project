import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Recipe } from '../../user-dashboard.model';

@Component({
  selector: 'app-recent-recipes',
  imports: [CommonModule, RouterModule],
  templateUrl: './recent-recipes.html',
  styleUrl: './recent-recipes.css',
})
export class RecentRecipes {

  recipes: Recipe[] = [
    {
      id: 1,
      name: 'Pâtes Carbonara',
      image: '🍝',
      prepTime: 25,
      difficulty: 'Facile',
      category: 'Italien',
      isFavorite: true
    },
    {
      id: 2,
      name: 'Bowl Buddha',
      image: '🥗',
      prepTime: 15,
      difficulty: 'Facile',
      category: 'Végétarien',
      isFavorite: false
    },
    {
      id: 3,
      name: 'Tajine Poulet',
      image: '🍲',
      prepTime: 45,
      difficulty: 'Moyen',
      category: 'Marocain',
      isFavorite: true
    },
    {
      id: 4,
      name: 'Sushi Maison',
      image: '🍣',
      prepTime: 60,
      difficulty: 'Difficile',
      category: 'Japonais',
      isFavorite: false
    }
  ];

  toggleFavorite(recipe: Recipe): void {
    recipe.isFavorite = !recipe.isFavorite;
  }
}
