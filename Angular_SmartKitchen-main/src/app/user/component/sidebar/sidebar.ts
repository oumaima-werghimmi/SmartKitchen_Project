import { Component,inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../../auth/auth.service';

@Component({
  selector: 'app-sidebar',
  imports: [CommonModule, RouterModule],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css',
})
export class Sidebar {

  private router = inject(Router);
  private readonly authService = inject(AuthService);

  username : string = "jihad";
  isCollapsed = false;
  activeItem = 'dashboard';

  menuItems = [
    { path: 'dashboard/addingrediant', icon: '👥', label: 'Ajouter des ingrediants', color: '#A8E6CF' },
    { path: 'dashboard', icon: '🍳', label: 'Tableau de bord', color: '#FF6B6B' },
    { path: 'dashboard/myrecipe', icon: '📖', label: 'Mes recettes', color: '#4ECDC4', count: 24 },
    { path: 'dashboard/inventory', icon: '🥕', label: 'Inventaire', color: '#45B7D1', count: 156 },
    { path: 'dashboard/shopping', icon: '🛒', label: 'Liste de courses', color: '#96CEB4', count: 8 },
    { path: 'meal-planner', icon: '📅', label: 'Planificateur', color: '#FFEAA7' },
    { path: 'favorites', icon: '❤️', label: 'Favoris', color: '#FF9999', count: 12 }    
  ];

  kitchenStats = {
    recipesCreated: 48,
    mealsPlanned: 21,
    shoppingDays: 3
  };

  toggleSidebar() {
    this.isCollapsed = !this.isCollapsed;
  }

  setActiveItem(path: string) {
    this.activeItem = path;
    this.router.navigate([`/user/${path}`]);
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['login']);
  }

}
