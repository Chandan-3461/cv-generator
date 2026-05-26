
import React from 'react'
import './Resume.css'
import { Phone, Mail, MapPin, Linkedin } from "lucide-react";
import Logo from '../assets/Pratiti_Logo.png';
import EducationSection from './EducationSection';

const ResumeContainer = ({
    resumeRef,
    data,
    updateField,
    updateSkill,
    deleteSkill,
    addSkill,
    addExperience,
    updateExpField,
    deleteExperience,
    addPoint,
    updatePoint,
    deletePoint,
    addProject,
    updateProject,
    deleteProject,
    updateEducation
}) => {
    return (
        <div
            id="resume-container"
            ref={resumeRef}
            style={{
                width: "210mm",
                margin: "0 auto",
                background: "white",
                padding: "15mm",
                boxShadow: "0 2px 8px rgba(0, 0, 0, 0.08)",
                fontSize: "10.5pt",
                lineHeight: "1.35",
                color: "#333",
                borderRadius: "8px",
                border: "1px solid #e8ebed",
            }}
        >
            {/* HEADER */}
            <div
                style={{
                    margin: "-15mm -15mm 20px -15mm",
                    padding: "25px 30px",
                    background: "white",
                    borderBottom: "4px solid #005bae",
                    display: "flex",
                    justifyContent: "space-between",
                    alignItems: "flex-start",
                    position: "relative",
                }}
            >
                {/* Left section: Name & Designation */}
                <div>
                    <img
                        src={Logo}
                        alt="Pratiti Logo"
                        style={{ width: "90px", height: "auto" }}
                    />

                    <h1
                        style={{
                            color: "#005bae",
                            fontSize: "32px",
                            margin: "6px 0",
                            marginTop: "30px",
                            fontWeight: "bold",
                        }}
                    >
                        <input
                            value={data.name}
                            onChange={(e) => updateField("name", e.target.value)}
                            style={{
                                border: "none",
                                background: "transparent",
                                color: "#005bae",
                                fontSize: "32px",
                                fontWeight: "bold",
                                width: "100%",
                                outline: "none",
                            }}
                        />
                    </h1>

                    <p
                        style={{
                            color: "#005bae",
                            fontSize: "18px",
                            margin: "0",
                            fontWeight: "500",
                        }}
                    >
                        <input
                            value={data.designation}
                            onChange={(e) => updateField("designation", e.target.value)}
                            style={{
                                border: "none",
                                background: "transparent",
                                color: "#005bae",
                                fontSize: "18px",
                                width: "100%",
                                outline: "none",
                            }}
                        />
                    </p>
                </div>

                {/* Right section: Resume title + employee details */}
                <div
                    style={{
                        position: "absolute",
                        top: "25px",
                        right: "30px",
                        color: "#005bae",
                        fontWeight: "600",
                    }}
                >
                    <p style={{ fontSize: "16px", marginBottom: "8px" }}>
                        Internal Employee Resume
                    </p>

                    <div style={{ display: "flex", flexDirection: "column", gap: "4px", fontSize: "12px" }}>
                        <div style={{ display: "flex", alignItems: "center", gap: "4px" }}>
                            <Phone size={12} />
                            <span>{data.phone}</span>
                        </div>
                        <div style={{ display: "flex", alignItems: "center", gap: "4px" }}>
                            <Mail size={12} />
                            <span>{data.email}</span>
                        </div>
                        <div style={{ display: "flex", alignItems: "center", gap: "4px" }}>
                            <MapPin size={12} />
                            <span>{data.location}</span>
                        </div>
                        <div style={{ display: "flex", alignItems: "center", gap: "4px" }}>
                            <Linkedin size={12} />
                            <span>{data.linkedin}</span>
                        </div>
                    </div>
                </div>
            </div>

            {/* SNAPSHOT */}
            <div className='avoid-break'>
                <h2
                    style={{
                        color: "#005bae",
                        fontSize: "16px",
                        borderBottom: "2px solid #005bae",
                        paddingBottom: "6px",
                        display: "inline-block",
                        marginBottom: "8px",
                        marginTop: "0",
                    }}
                >
                    SNAPSHOT
                </h2>

                <div
                    style={{
                        marginBottom: "15px",
                        lineHeight: "1.4",
                        fontSize: "10.5pt",
                    }}
                >
                    <textarea
                        value={data.snapshot}
                        onChange={(e) => updateField("snapshot", e.target.value)}
                        placeholder="Write a brief summary about yourself..."
                        style={{
                            width: "100%",
                            padding: "8px",
                            fontSize: "10.5pt",
                            border: "1px solid #bfc6d6",
                            borderRadius: "4px",
                            resize: "none",
                            overflow: "hidden",
                            lineHeight: "1.4",
                            background: "white",
                            fontFamily: "'Calibri', sans-serif",
                        }}
                        rows={3}
                        ref={(el) => {
                            if (el) {
                                el.style.height = "auto";
                                el.style.height = el.scrollHeight + "px";
                            }
                        }}
                        onInput={(e) => {
                            e.target.style.height = "auto";
                            e.target.style.height = e.target.scrollHeight + "px";
                        }}
                    />
                </div>
            </div>

            {/* SKILLS */}
            <div className='avoid-break'>
                <h2
                    style={{
                        color: "#005bae",
                        fontSize: "16px",
                        borderBottom: "2px solid #005bae",
                        paddingBottom: "6px",
                        display: "inline-block",
                        margin: "15px 0 8px",
                    }}
                >
                    KEY SKILLS
                    <span className="edit-only" style={{ marginLeft: "12px", fontSize: "11px" }}>
                        <button
                            onClick={addSkill}
                            style={{
                                background: "#005bae",
                                color: "white",
                                border: "none",
                                padding: "4px 10px",
                                borderRadius: "4px",
                                fontSize: "10px",
                                cursor: "pointer",
                            }}
                        >
                            + Add
                        </button>
                    </span>
                </h2>

                <div
                    style={{
                        display: "grid",
                        gridTemplateColumns: "repeat(4, 1fr)",
                        gap: "6px",
                        marginBottom: "12px",
                    }}
                    className="avoid-break"
                >
                    {data.skills.map((skill, i) => (
                        <div
                            key={i}
                            className="skill-item"
                            style={{
                                display: "flex",
                                alignItems: "center",
                                padding: "4px",
                                background: "#f8fbff",
                                borderRadius: "4px",
                                fontSize: "10pt",
                            }}
                        >
                            <span
                                style={{
                                    color: "#005bae",
                                    marginRight: "4px",
                                    fontSize: "12px",
                                }}
                            >
                                •
                            </span>
                            <input
                                value={skill}
                                placeholder="Enter skill"
                                onChange={(e) => updateSkill(i, e.target.value)}
                                style={{
                                    border: "none",
                                    background: "transparent",
                                    fontSize: "10pt",
                                    outline: "none",
                                    width: "100%",
                                }}
                            />
                            <button
                                className="edit-only"
                                onClick={() => deleteSkill(i)}
                                style={{
                                    color: "#e74c3c",
                                    background: "none",
                                    border: "none",
                                    marginLeft: "4px",
                                    cursor: "pointer",
                                    fontSize: "10px",
                                }}
                            >
                                ✕
                            </button>
                        </div>
                    ))}
                </div>
            </div>

            {/* Education */}
            <EducationSection educationData={data.education} updateEducation={updateEducation} />

            {/* EXPERIENCE */}
            <div className='avoid-break'>
                <h2
                    style={{
                        color: "#005bae",
                        fontSize: "16px",
                        borderBottom: "2px solid #005bae",
                        paddingBottom: "6px",
                        display: "inline-block",
                        margin: "15px 0 8px",
                    }}
                >
                    WORK EXPERIENCE
                    <span className="edit-only" style={{ marginLeft: "12px" }}>
                        <button
                            onClick={addExperience}
                            style={{
                                background: "#005bae",
                                color: "white",
                                padding: "4px 10px",
                                borderRadius: "4px",
                                fontSize: "10px",
                                border: "none",
                                cursor: "pointer",
                            }}
                        >
                            + Add
                        </button>
                    </span>
                </h2>

                {data.experience.map((exp, i) => (
                    <div key={i} className="experience-item avoid-break" style={{ marginBottom: "18px" }}>
                        <div style={{ display: "flex", justifyContent: "space-between", alignItems: "flex-start", marginBottom: "4px" }}>
                            <h3 style={{ color: "#005bae", fontSize: "14px", margin: "0", flex: 1 }}>
                                <input
                                    value={exp.company}
                                    placeholder="Company Name"
                                    onChange={(e) => updateExpField(i, "company", e.target.value)}
                                    style={{ border: "none", background: "transparent", color: "#005bae", fontSize: "14px", fontWeight: "bold", width: "100%", outline: "none" }}
                                />
                            </h3>

                            <button className="edit-only" onClick={() => deleteExperience(i)} style={{ background: "#e74c3c", color: "white", padding: "3px 8px", borderRadius: "4px", fontSize: "9px", border: "none", cursor: "pointer" }}>
                                Delete
                            </button>
                        </div>

                        <p style={{ fontStyle: "italic", color: "#555", margin: "0 0 6px 0", fontSize: "10pt" }}>
                            {exp.designation && (
                                <>
                                    <input
                                        value={exp.designation}
                                        placeholder="Designation"
                                        onChange={(e) => {
                                            updateExpField(i, "designation", e.target.value);
                                            e.target.style.width = (e.target.value.length + 1) + "ch";
                                        }}
                                        style={{
                                            border: "none",
                                            background: "transparent",
                                            fontSize: "10pt",
                                            outline: "none",
                                            width: (exp.designation.length + 1) + "ch"
                                        }}
                                    />
                                    {exp.location || exp.duration ? <span> | </span> : null}
                                    
                                </>
                            )}

                            {exp.location && (
                                <>
                                    <input
                                        value={exp.location}
                                        placeholder="Location"
                                        onChange={(e) => updateExpField(i, "location", e.target.value)}
                                        style={{
                                            border: "none",
                                            background: "transparent",
                                            fontSize: "10pt",
                                            outline: "none",
                                        }}
                                    />
                                    {exp.duration ? <span> | </span> : null}
                                </>
                            )}

                            {exp.duration && (
                                <input
                                    value={exp.duration}
                                    placeholder="Duration"
                                    onChange={(e) => {updateExpField(i, "duration", e.target.value);
                            e.target.style.width = (e.target.value.length + 1) + "ch";
                                }}
                                    style={{
                                        border: "none",
                                        background: "transparent",
                                        fontSize: "10pt",
                                outline: "none",
                                width: (exp.duration.length + 1) + "ch" 
                                    }}
                                />
                            )}
                        </p>

                        <button className="edit-only" onClick={() => addPoint(i)} style={{ background: "#005bae", color: "white", padding: "3px 8px", borderRadius: "3px", fontSize: "9px", marginBottom: "6px", border: "none", cursor: "pointer" }}>
                            + Add Point
                        </button>

                        <ul style={{ margin: "6px 0 0 16px", listStyleType: "disc", paddingLeft: "12px" }}>
                            {exp.points.map((point, j) => (
                                <li key={j} className="point-item" style={{ marginBottom: "4px", position: "relative", lineHeight: "1.3" }}>
                                    <textarea
                                        value={point}
                                        placeholder="Enter point"
                                        onChange={(e) => updatePoint(i, j, e.target.value)}
                                        style={{
                                            border: "1px solid #ddd",
                                            padding: "3px 5px",
                                            borderRadius: "3px",
                                            background: "transparent",
                                            width: "100%",
                                            fontSize: "10pt",
                                            outline: "none",
                                            resize: "none",
                                            overflow: "hidden",
                                            lineHeight: "1.3",
                                            height: "auto",
                                        }}
                                        rows={1}
                                        ref={(el) => {
                                            if (el) {
                                                el.style.height = "auto";
                                                el.style.height = el.scrollHeight + "px";
                                            }
                                        }}
                                        onInput={(e) => {
                                            e.target.style.height = "auto";
                                            e.target.style.height = e.target.scrollHeight + "px";
                                        }}
                                    />
                                </li>
                            ))}
                        </ul>
                    </div>
                ))}
            </div>

            {/* PROJECTS */}
            <div className="avoid-break" style={{ marginBottom: "20px" }}>
                <h2
                    style={{
                        color: "#005bae",
                        fontSize: "16px",
                        borderBottom: "2px solid #005bae",
                        paddingBottom: "6px",
                        display: "inline-block",
                        margin: "15px 0 8px",
                    }}
                >
                    KEY PROJECTS
                    <span className="edit-only" style={{ marginLeft: "12px" }}>
                        <button
                            onClick={addProject}
                            style={{
                                background: "#005bae",
                                color: "white",
                                padding: "4px 10px",
                                borderRadius: "4px",
                                fontSize: "10px",
                                border: "none",
                                cursor: "pointer",
                            }}
                        >
                            + Add
                        </button>
                    </span>
                </h2>

                {data.projects.map((proj, i) => (
                    <div key={i} className="project-item avoid-break" style={{ marginBottom: "15px", paddingBottom: "0" }}>
                        <div style={{ display: "flex", justifyContent: "space-between", gap: "8px", alignItems: "flex-start" }}>
                            <div style={{ flex: 1 }}>
                                <div style={{ marginBottom: "4px" }}>
                                    <input
                                        value={proj.name}
                                        placeholder="Project Name"
                                        onChange={(e) => updateProject(i, "name", e.target.value)}
                                        style={{
                                            border: "none",
                                            background: "transparent",
                                            color: "#005bae",
                                            fontSize: "12px",
                                            fontWeight: "bold",
                                            outline: "none",
                                            width: "100%",
                                        }}
                                    />
                                    <span style={{ color: "#005bae", margin: "0 6px" }}></span>
                                    <input
                                        value={proj.duration}
                                        placeholder="Duration"
                                        onChange={(e) => {
                                            updateProject(i, "duration", e.target.value);
                                            e.target.style.width = (e.target.value.length + 1) + "ch";
                                        }}
                                        style={{
                                            border: "none",
                                            background: "transparent",
                                            color: "#005bae",
                                            fontSize: "12px",
                                            fontWeight: "bold",
                                            outline: "none",
                                            minWidth: "150px",
                                            width: ((proj.duration?.length ||0)+ 1) + "ch",
                                        }}
                                    />
                                </div>

                                <textarea
                                    value={proj.desc}
                                    onChange={(e) => updateProject(i, "desc", e.target.value)}
                                    placeholder="Describe your project..."
                                    style={{
                                        width: "100%",
                                        padding: "6px",
                                        fontSize: "10pt",
                                        border: "1px solid #bfc6d6",
                                        borderRadius: "4px",
                                        resize: "none",
                                        overflow: "hidden",
                                        background: "white",
                                        lineHeight: "1.3",
                                        fontFamily: "'Calibri', sans-serif",
                                    }}
                                    rows={2}
                                    ref={(el) => {
                                        if (el) {
                                            el.style.height = "auto";
                                            el.style.height = el.scrollHeight + "px";
                                        }
                                    }}
                                    onInput={(e) => {
                                        e.target.style.height = "auto";
                                        e.target.style.height = e.target.scrollHeight + "px";
                                    }}
                                />
                            </div>

                            <button
                                className="edit-only"
                                onClick={() => deleteProject(i)}
                                style={{
                                    background: "#e74c3c",
                                    color: "white",
                                    padding: "3px 8px",
                                    borderRadius: "4px",
                                    fontSize: "9px",
                                    border: "none",
                                    cursor: "pointer",
                                }}
                            >
                                Delete
                            </button>
                        </div>
                    </div>
                ))}
            </div>
        </div>
    )
}

export default ResumeContainer

