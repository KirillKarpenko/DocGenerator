import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { NavbarComponent } from '../navbar/navbar.component';
import { DocumentService } from '../../services/document.service';
import { DocumentDto } from '../../models/models';

@Component({
  selector: 'app-my-templates',
  standalone: true,
  imports: [CommonModule, NavbarComponent],
  templateUrl: './my-templates.component.html',
  styleUrls: ['./my-templates.component.scss'],
})
export class MyTemplatesComponent implements OnInit {
  documents: DocumentDto[] = [];
  loading = true;
  error = '';

  constructor(private documentService: DocumentService, private router: Router) {}

  ngOnInit(): void {
    this.documentService.getAll().subscribe({
      next: (docs) => {
        this.documents = Array.isArray(docs) ? docs : [];
        this.loading = false;
      },
      error: () => { this.error = 'Failed to load documents.'; this.loading = false; },
    });
  }

  viewDocument(id: string): void {
    this.router.navigate(['/my-templates', id]);
  }
}
