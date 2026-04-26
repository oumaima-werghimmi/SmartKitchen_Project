import { Component, Input,inject } from '@angular/core';
import { AuthService } from '../../../auth/auth.service';

@Component({
  selector: 'app-header',
  imports: [],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header {
  @Input() userName: string = '';
  private authService = inject(AuthService);

  notifications = [
    { id: 1, message: 'Votre liste de courses est prête', time: '5 min', read: false },
    { id: 2, message: '3 ingrédients arrivent à expiration', time: '1 heure', read: false },
    { id: 3, message: 'Nouvelle recette ajoutée', time: '2 heures', read: true }
  ];
  
  showNotifications = false;

  logout(): void {
    this.authService.logout();
  }

  toggleNotifications(): void {
    this.showNotifications = !this.showNotifications;
  }
}
