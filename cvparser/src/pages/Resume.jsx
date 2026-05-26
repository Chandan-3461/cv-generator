import React, { useEffect, useRef, useState } from "react";
import { Upload, Download, FileText, AlertCircle } from "lucide-react";
import ResumeContainer from "../components/ResumeContainer";
import '../components/Resume.css';

export default function ResumeBuilder() {
    const resumeRef = useRef();
    const [isUploading, setIsUploading] = useState(false);
    const [isParsed, setIsParsed] = useState(false);
    const [fileName, setFileName] = useState("");

    const [data, setData] = useState({
        name: "",
        designation: "",
        phone: "",
        email: "",
        location: "",
        linkedin: "",
        snapshot: "",
        skills: [],
        experience: [],
        projects: [],
        education: []
    });

    const fetchCandidateData = async (file) => {
        setIsUploading(true);
        try {
            const formData = new FormData();
            formData.append("Files", file);

            const res = await fetch("api/cv-screening/parse", {
                method: "POST",
                body: formData
            });

            if (!res.ok) {
                throw new Error(`HTTP error! status: ${res.status}`);
            }

            const jsonData = await res.json();
            const candidate = jsonData.results[0].candidate;

            setData({
                name: candidate.name || "",
                designation: candidate.designation || "",
                phone: candidate.phone || "",
                email: candidate.email || "",
                location: candidate.location || "",
                linkedin: candidate.linkedin || "",
                snapshot: candidate.snapshot || "",
                skills: candidate.skills || [],
                experience: candidate.experience || [],
                projects: candidate.projects || [],
                education: candidate.educations || []
            });

            setIsParsed(true);
            setFileName(file.name);
        } catch (err) {
            console.error("Upload error:", err);
            alert("Failed to parse resume. Please try again.");
        } finally {
            setIsUploading(false);
        }
    };

    const updateField = (field, value) => {
        setData((prev) => ({ ...prev, [field]: value }));
    };

    const addSkill = () => {
        setData((prev) => ({
            ...prev,
            skills: [...prev.skills, ""]
        }));
    };

    const deleteSkill = (index) => {
        setData((prev) => ({
            ...prev,
            skills: prev.skills.filter((_, i) => i !== index)
        }));
    };

    const updateSkill = (index, value) => {
        setData((prev) => ({
            ...prev,
            skills: prev.skills.map((skill, i) => i === index ? value : skill)
        }));
    };

    const addExperience = () => {
        setData((prev) => ({
            ...prev,
            experience: [
                ...prev.experience,
                {
                    company: "",
                    designation: "",
                    duration: "",
                    location: "",
                    points: [""]
                }
            ]
        }));
    };


    const deleteExperience = (index) => {
        setData((prev) => ({
            ...prev,
            experience: prev.experience.filter((_, i) => i !== index)
        }));
    };

    const updateExpField = (index, field, value) => {
        setData((prev) => ({
            ...prev,
            experience: prev.experience.map((exp, i) =>
                i === index ? { ...exp, [field]: value } : exp
            )
        }));
    };

    const addPoint = (expIndex) => {
        setData((prev) => {
            const newExp = [...prev.experience];

            newExp[expIndex] = {
                ...newExp[expIndex],
                points: [...newExp[expIndex].points, ""]
            };

            return { ...prev, experience: newExp };
        });
    };


    const deletePoint = (expIndex, pointIndex) => {
        setData((prev) => {
            const newExp = [...prev.experience];
            newExp[expIndex].points = newExp[expIndex].points.filter(
                (_, i) => i !== pointIndex
            );
            return { ...prev, experience: newExp };
        });
    };

    const updatePoint = (expIndex, pointIndex, value) => {
        setData((prev) => {
            const newExp = [...prev.experience];
            newExp[expIndex].points[pointIndex] = value;
            return { ...prev, experience: newExp };
        });
    };

    const addProject = () => {
        setData((prev) => ({
            ...prev,
            projects: [
                ...prev.projects,
                {
                    name: "",
                    duration: "",
                    desc: ""
                }
            ]
        }));
    };


    const deleteProject = (index) => {
        setData((prev) => ({
            ...prev,
            projects: prev.projects.filter((_, i) => i !== index)
        }));
    };

    const updateProject = (index, field, value) => {
        setData((prev) => ({
            ...prev,
            projects: prev.projects.map((proj, i) =>
                i === index ? { ...proj, [field]: value } : proj
            )
        }));
    };

    const updateEducation = (index, field, value) => {
        const newEd = [...data.education];
        newEd[index][field] = value;
        setData({ ...data, education: newEd });
    };

    const downloadPDF = () => {
        if (!isParsed) {
            alert("Please upload and parse a resume first!");
            return;
        }

        // Open print dialog with the resume content
        window.print();
    };

    return (
        <>
            <style>{`
            @media print {
    body * {
        visibility: hidden;
    }
    
    #resume-container, #resume-container * {
        visibility: visible;
    }

    .skill-item:has(input[value=""]) {
        display: none !important;
    }

    .experience-item:has(input[value=""]:not([placeholder])) {
        display: none !important;
    }

    /* Hide empty bullet points in print */
.point-item:has(textarea:placeholder-shown) {
    display: none !important;
}


    .project-item:has(input[value=""]:not([placeholder])):has(textarea:empty) {
    display: none !important;
  }

  /* Hide empty separators */
  .project-item input[value=""] + .sep {
    display: none !important;
  }

    .edit-only {
        display: none !important;
    }
    
    #resume-container {
        position: absolute;
        left: 0;
        top: 0;
        width: 210mm;
        margin: 0;
        padding: 0;
        box-shadow: none !important;
    }
    
    .edit-only {
        display: none !important;
    }
    
    .no-print {
        display: none !important;
    }
    
    @page {
        margin: 0;
        size: A4;
    }
    
    body {
        overflow: hidden;
    }
    
    html, body {
        height: auto;
        margin: 0;
        padding: 0;
    }

    /* Keep inputs/textarea clean */
    textarea, input {
        border: none !important;
        outline: none !important;
        box-shadow: none !important;
        background: transparent !important;
        resize: none !important;
    }

    /* HIDE empty inputs in print */
    input[value=""], textarea:empty {
        display: none !important;
    }
}

            `}</style>
            <div
                style={{
                    padding: "40px 20px",
                    background: "#f5f7fa",
                    minHeight: "100vh",
                    fontFamily: "'Segoe UI', 'Calibri', sans-serif",
                }}
            >
                {/* Heading */}
                <h1
                    className="no-print"
                    style={{
                        textAlign: "center",
                        color: "#2c3e50",
                        fontSize: "42px",
                        marginBottom: "10px",
                        fontWeight: "700",
                        letterSpacing: "-0.5px",
                    }}
                >
                    Pratiti Internal Resume Builder
                </h1>

                {/* Sub Heading */}
                <p className="no-print" style={{ textAlign: "center", color: "#7f8c8d", marginBottom: "50px", fontSize: "17px", fontWeight: "400" }}>
                    Upload your resume, edit the content, and download a professionally formatted PDF
                </p>

                {/* Upload Section */}
                <div className="no-print" style={{
                    textAlign: "center",
                    marginBottom: "40px",
                    display: "flex",
                    justifyContent: "center",
                    alignItems: "center",
                    gap: "15px",
                    flexWrap: "wrap",
                    padding: "30px 20px",
                    background: "white",
                    borderRadius: "16px",
                    maxWidth: "1100px",
                    margin: "0 auto 40px",
                    boxShadow: "0 2px 8px rgba(0, 0, 0, 0.08)",
                    border: "1px solid #e8ebed",
                }}>
                    <label
                        htmlFor="cvFile"
                        style={{
                            background: isParsed
                                ? "#10b981"
                                : "#005bae",
                            color: "white",
                            padding: "16px 35px",
                            borderRadius: "10px",
                            fontSize: "16px",
                            cursor: isUploading ? "not-allowed" : "pointer",
                            display: "inline-flex",
                            alignItems: "center",
                            gap: "10px",
                            boxShadow: "0 4px 12px rgba(0, 91, 174, 0.2)",
                            transition: "all 0.3s ease",
                            opacity: isUploading ? 0.6 : 1,
                            fontWeight: "600",
                            border: "none",
                            transform: "translateY(0)",
                        }}
                        onMouseEnter={(e) => {
                            if (!isUploading) {
                                e.target.style.transform = "translateY(-2px)";
                                e.target.style.boxShadow = "0 6px 16px rgba(0, 91, 174, 0.3)";
                            }
                        }}
                        onMouseLeave={(e) => {
                            e.target.style.transform = "translateY(0)";
                            e.target.style.boxShadow = "0 4px 12px rgba(0, 91, 174, 0.2)";
                        }}
                    >
                        <Upload size={20} />
                        {isUploading ? "Uploading..." : isParsed ? "✓ Resume Uploaded" : "Upload Resume"}
                    </label>

                    <input
                        id="cvFile"
                        type="file"
                        accept=".pdf,.doc,.docx"
                        style={{ display: "none" }}
                        onChange={(e) => {
                            const file = e.target.files[0];
                            if (file) fetchCandidateData(file);
                        }}
                        disabled={isUploading}
                    />

                    <button
                        onClick={downloadPDF}
                        disabled={!isParsed}
                        style={{
                            padding: "16px 35px",
                            fontSize: "16px",
                            background: isParsed
                                ? "#005bae"
                                : "#d1d5db",
                            color: "white",
                            border: "none",
                            borderRadius: "10px",
                            cursor: isParsed ? "pointer" : "not-allowed",
                            fontWeight: "600",
                            boxShadow: isParsed ? "0 4px 12px rgba(0, 91, 174, 0.2)" : "none",
                            transition: "all 0.3s ease",
                            display: "inline-flex",
                            alignItems: "center",
                            gap: "10px",
                            opacity: isParsed ? 1 : 0.6,
                            transform: "translateY(0)",
                        }}
                        onMouseEnter={(e) => {
                            if (isParsed) {
                                e.target.style.transform = "translateY(-2px)";
                                e.target.style.boxShadow = "0 6px 16px rgba(0, 91, 174, 0.3)";
                            }
                        }}
                        onMouseLeave={(e) => {
                            if (isParsed) {
                                e.target.style.transform = "translateY(0)";
                                e.target.style.boxShadow = "0 4px 12px rgba(0, 91, 174, 0.2)";
                            }
                        }}
                    >
                        <Download size={20} />
                        Download PDF
                    </button>
                </div>

                {/* Info Banner */}
                {isParsed && (
                    <div className="no-print" style={{
                        display: "flex",
                        alignItems: "center",
                        justifyContent: "center",
                        gap: "10px",
                        background: "#fef3c7",
                        padding: "14px 24px",
                        borderRadius: "10px",
                        color: "#92400e",
                        fontSize: "14px",
                        border: "1px solid #fde68a",
                        maxWidth: "fit-content",
                        margin: "0 auto 30px",
                        fontWeight: "500",
                    }}>
                        <AlertCircle size={18} />
                        <span>💡 Click Download, then choose "Save as PDF" in the print dialog</span>
                    </div>
                )}

                {!isParsed && (
                    <div className="no-print" style={{
                        textAlign: "center",
                        padding: "80px 40px",
                        background: "white",
                        borderRadius: "16px",
                        maxWidth: "700px",
                        margin: "0 auto",
                        boxShadow: "0 2px 8px rgba(0, 0, 0, 0.08)",
                        border: "1px solid #e8ebed",
                    }}>
                        <div style={{
                            width: "100px",
                            height: "100px",
                            background: "#005bae",
                            borderRadius: "50%",
                            display: "flex",
                            alignItems: "center",
                            justifyContent: "center",
                            margin: "0 auto 30px",
                        }}>
                            <Upload size={50} style={{ color: "white" }} />
                        </div>
                        <h3 style={{ color: "#2c3e50", fontSize: "28px", marginBottom: "15px", fontWeight: "700" }}>
                            Get Started
                        </h3>
                        <p style={{ color: "#7f8c8d", fontSize: "16px", lineHeight: "1.8", marginBottom: "0" }}>
                            Upload your resume in <strong>PDF, DOC, or DOCX</strong> format to begin editing.<br />
                            The system will automatically parse your information and populate the template.
                        </p>
                    </div>
                )}

                {/* RESUME A4 */}
                {isParsed && (
                    <ResumeContainer
                        resumeRef={resumeRef}
                        data={data}
                        updateField={updateField}
                        updateSkill={updateSkill}
                        deleteSkill={deleteSkill}
                        addSkill={addSkill}
                        addExperience={addExperience}
                        updateExpField={updateExpField}
                        deleteExperience={deleteExperience}
                        addPoint={addPoint}
                        updatePoint={updatePoint}
                        deletePoint={deletePoint}
                        addProject={addProject}
                        updateProject={updateProject}
                        deleteProject={deleteProject}
                        updateEducation={updateEducation}
                    />
                )}

            </div>
        </>
    );
}