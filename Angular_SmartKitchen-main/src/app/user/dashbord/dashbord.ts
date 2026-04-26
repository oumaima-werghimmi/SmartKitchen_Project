import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Header } from '../component/header/header';
import { Sidebar } from '../component/sidebar/sidebar';
import { StatsCards } from '../component/stats-cards/stats-cards';

@Component({
  selector: 'app-dashbord',
  imports: [
    CommonModule,
    RouterModule,
    Header,
    Sidebar,
  ],
  templateUrl: './dashbord.html',
  styleUrl: './dashbord.css',
})
export class Dashbord {

  userName = 'Chef jihad';
  currentDate = new Date();
}
