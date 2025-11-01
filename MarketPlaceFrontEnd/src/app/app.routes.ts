import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { noAuthGuard } from './core/guards/no-auth.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./features/home/home').then(m => m.HomeComponent)
  },
  {
    path: 'marketplace',
    loadComponent: () => import('./features/marketplace/marketplace').then(m => m.MarketplaceComponent)
    // canActivate: [authGuard] // Se puede agregar cuando esté implementado
  },
  {
    path: 'dashboard',
    loadComponent: () => import('./features/dashboard/dashboard').then(m => m.DashboardComponent),
    canActivate: [authGuard]
  },
  {
    path: 'profile',
    loadComponent: () => import('./features/profile/profile').then(m => m.ProfileComponent),
    canActivate: [authGuard]
  },
  {
    path: 'listings/create',
    loadComponent: () => import('./features/listings/create-listing/create-listing').then(m => m.CreateListingComponent),
    canActivate: [authGuard]
  },
  {
    path: 'listings/my',
    loadComponent: () => import('./features/listings/my-listings/my-listings').then(m => m.MyListingsComponent),
    canActivate: [authGuard]
  },
  {
    path: 'listings/:id/edit',
    loadComponent: () => import('./features/listings/edit-listing/edit-listing').then(m => m.EditListingComponent),
    canActivate: [authGuard]
  },
  {
    path: 'listings/:id',
    loadComponent: () => import('./features/listings/listing-detail/listing-detail').then(m => m.ListingDetailComponent)
  },
  {
    path: 'messages',
    loadComponent: () => import('./features/messages/conversations-list/conversations-list').then(m => m.ConversationsListComponent),
    canActivate: [authGuard]
  },
  {
    path: 'messages/:id',
    loadComponent: () => import('./features/messages/chat-window/chat-window').then(m => m.ChatWindowComponent),
    canActivate: [authGuard]
  },
  {
    path: 'auth',
    children: [
      {
        path: 'login',
        loadComponent: () => import('./features/auth/login/login').then(m => m.LoginComponent),
        canActivate: [noAuthGuard]
      },
      {
        path: 'register',
        loadComponent: () => import('./features/auth/register/register').then(m => m.RegisterComponent),
        canActivate: [noAuthGuard]
      }
    ]
  },
  {
    path: '**',
    redirectTo: ''
  }
];

