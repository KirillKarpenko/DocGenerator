import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { NavbarComponent } from '../navbar/navbar.component';
import { DocumentService } from '../../services/document.service';
import { DocumentDto } from '../../models/models';

@Component({
  selector: 'app-document-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './document-detail.component.html',
  styleUrls: ['./document-detail.component.scss'],
})
export class DocumentDetailComponent implements OnInit {
  document: DocumentDto | null = null;
  fieldValues: Record<string, string> = {};
  fieldEntries: { name: string; value: string }[] = [];
  previewHtml: SafeHtml = '';
  loading = true;
  editMode = false;
  saving = false;
  error = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private documentService: DocumentService,
    private sanitizer: DomSanitizer
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.documentService.getById(id).subscribe({
      next: (doc) => {
        this.document = doc;
        this.fieldValues = doc.dataJson ? JSON.parse(doc.dataJson) : {};
        this.rebuildEntries();
        this.updatePreview();
        this.loading = false;
      },
      error: () => { this.error = 'Failed to load document.'; this.loading = false; },
    });
  }

  rebuildEntries(): void {
    this.fieldEntries = Object.entries(this.fieldValues).map(([name, value]) => ({
      name,
      value,
    }));
  }

  updatePreview(): void {
    let html = this.document?.templateContent ?? '';
    Object.entries(this.fieldValues).forEach(([name, value]) => {
      html = html.replace(new RegExp(`<${name}>`, 'g'), `<u>${value}</u>`);
    });
    this.previewHtml = this.sanitizer.bypassSecurityTrustHtml(html);
  }

  toggleEdit(): void { this.editMode = !this.editMode; }

  saveEdit(): void {
    if (!this.document) return;
    this.saving = true;
    this.documentService.update(this.document.id, {
      id: this.document.id,
      userId: this.document.userId,
      dataJson: JSON.stringify(this.fieldValues),
      name: this.document.name,
    }).subscribe({
      next: () => {
        this.rebuildEntries();
        this.editMode = false;
        this.saving = false;
      },
      error: () => { this.error = 'Failed to save.'; this.saving = false; },
    });
  }

  downloadPdf(): void {
    if (!this.document) return;
    this.documentService.exportPdf(this.document.id).subscribe({
      next: (blob) => {
        const url = URL.createObjectURL(blob);
        const a = window.document.createElement('a');
        a.href = url;
        a.download = `${this.document!.name || 'document'}.pdf`;
        a.click();
        URL.revokeObjectURL(url);
      },
      error: () => { this.error = 'Export failed.'; },
    });
  }

  deleteDoc(): void {
    if (!this.document || !confirm('Delete this document?')) return;
    this.documentService.delete(this.document.id).subscribe({
      next: () => this.router.navigate(['/my-templates']),
      error: () => { this.error = 'Delete failed.'; },
    });
  }

  goBack(): void { this.router.navigate(['/my-templates']); }
}