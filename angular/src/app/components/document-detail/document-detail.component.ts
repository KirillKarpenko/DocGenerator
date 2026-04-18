import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { NavbarComponent } from '../navbar/navbar.component';
import { DocumentService } from '../../services/document.service';
import { TemplateService } from '../../services/template.service';
import { DocumentDto, TemplateField } from '../../models/models';

@Component({
  selector: 'app-document-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './document-detail.component.html',
  styleUrls: ['./document-detail.component.scss'],
})
export class DocumentDetailComponent implements OnInit {
  document: DocumentDto | null = null;
  fields: TemplateField[] = [];
  fieldValues: Record<string, string> = {};
  previewHtml = '';
  loading = true;
  editMode = false;
  saving = false;
  error = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private documentService: DocumentService,
    private templateService: TemplateService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.documentService.getById(id).subscribe({
      next: (doc) => {
        this.document = doc;
        this.fieldValues = doc.dataJson ? JSON.parse(doc.dataJson) : {};
        this.loadTemplate(doc.templateId);
      },
      error: () => { this.error = 'Failed to load document.'; this.loading = false; },
    });
  }

  loadTemplate(templateId: string): void {
    this.templateService.getById(templateId).subscribe({
      next: (t) => {
        this.fields = this.parseFields(t.fieldsJson);
        this.updatePreview(t.content);
        this.loading = false;
      },
      error: () => { this.loading = false; },
    });
  }

  parseFields(json?: string | null): TemplateField[] {
    if (!json) return [];
    try { return JSON.parse(json); } catch { return []; }
  }

  updatePreview(content?: string | null): void {
    const base = content ?? this.document?.templateContent ?? '';
    let html = base;
    this.fields.forEach(f => {
      const val = this.fieldValues[f.name] || `<u>${f.label}</u>`;
      html = html.replace(new RegExp(`{{\\s*${f.name}\\s*}}`, 'g'), `<u>${val}</u>`);
    });
    this.previewHtml = html;
  }

  get fieldEntries(): { label: string; name: string; value: string }[] {
    return this.fields.map(f => ({
      label: f.label,
      name: f.name,
      value: this.fieldValues[f.name] || '',
    }));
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
      next: () => { this.editMode = false; this.saving = false; },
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
