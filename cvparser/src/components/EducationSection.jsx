
import React from "react";
import "./EducationSection.css";

export default function EducationSection({ educationData, updateEducation }) {
    return (
        <div className="education-section avoid-break">
            <h2 className="education-title">EDUCATION & CERTIFICATIONS</h2>

            <div className="education-table-wrapper">
                <table className="education-table">
                    <thead>
                        <tr>
                            <th>Degree / Certification</th>
                            <th>University / Institute</th>
                            <th>Year of Passing</th>
                        </tr>
                    </thead>

                    <tbody>
                        {educationData.map((edu, i) => {
                            if (!edu.degree && !edu.institute && !edu.year) return null;

                            return (
                                <tr key={i} style={{ lineHeight: "1.2" }}> {/* Added line-height */}
                                    {/* READ-ONLY Degree */}
                                    <td className="read-only-cell" style={{ padding: "6px 8px" }}> {/* Reduced padding */}
                                        {edu.degree || "-"}
                                    </td>

                                    {/* READ-ONLY Institute */}
                                    <td className="read-only-cell" style={{ padding: "6px 8px" }}> {/* Reduced padding */}
                                        {edu.institute || "-"}
                                    </td>

                                    {/* Editable Year */}
                                    <td style={{ padding: "6px 8px" }}> {/* Reduced padding */}
                                        <input
                                            className="education-input"
                                            value={edu.year || ""}
                                            placeholder="Year"
                                            onChange={(e) =>
                                                updateEducation(i, "year", e.target.value)
                                            }
                                            style={{
                                                width: "100%",
                                                minWidth: "50px",
                                                fontSize: "10.5pt", // Slightly smaller
                                                padding: "4px", // Reduced padding
                                                lineHeight: "1.2" // Added
                                            }}
                                        />
                                    </td>
                                </tr>
                            );
                        })}
                    </tbody>
                </table>
            </div>
        </div>
    );
}