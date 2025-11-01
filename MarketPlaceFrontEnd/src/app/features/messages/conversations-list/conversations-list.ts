import { Component, ChangeDetectionStrategy, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MessageService } from '../../../core/services/message.service';
import { Conversation } from '../../../core/models/message.model';
import { NavbarComponent } from '../../../shared/components/navbar/navbar';

@Component({
  selector: 'app-conversations-list',
  imports: [CommonModule, RouterModule, NavbarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './conversations-list.html',
  styleUrl: './conversations-list.css'
})
export class ConversationsListComponent implements OnInit {
  private messageService = inject(MessageService);

  conversations = signal<Conversation[]>([]);
  loading = signal<boolean>(false);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.loadConversations();
  }

  loadConversations(): void {
    this.loading.set(true);
    this.error.set(null);

    this.messageService.getConversations().subscribe({
      next: (response) => {
        this.conversations.set(response.data);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al cargar las conversaciones');
        this.loading.set(false);
      }
    });
  }

  formatDate(dateString?: string): string {
    if (!dateString) return '';
    const date = new Date(dateString);
    const now = new Date();
    const diffMs = now.getTime() - date.getTime();
    const diffMins = Math.floor(diffMs / 60000);
    const diffHours = Math.floor(diffMs / 3600000);
    const diffDays = Math.floor(diffMs / 86400000);

    if (diffMins < 1) return 'Ahora';
    if (diffMins < 60) return `Hace ${diffMins} min`;
    if (diffHours < 24) return `Hace ${diffHours} h`;
    if (diffDays < 7) return `Hace ${diffDays} d`;
    
    return new Intl.DateTimeFormat('es-ES', {
      month: 'short',
      day: 'numeric'
    }).format(date);
  }

  onDeleteConversation(conversationId: number, event: Event): void {
    event.stopPropagation();
    event.preventDefault();
    
    if (!confirm('¿Estás seguro de que quieres eliminar esta conversación?')) {
      return;
    }

    this.messageService.deleteConversation(conversationId).subscribe({
      next: () => {
        // Remove conversation from list
        this.conversations.update(convs => convs.filter(c => c.id !== conversationId));
      },
      error: (err) => {
        alert(err.error?.message || 'Error al eliminar la conversación');
      }
    });
  }
}

